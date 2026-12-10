using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Greenshot.Base.Core;
using Greenshot.Base.Interfaces.Plugin;
using Greenshot.Base.Languages;
using Greenshot.Base.Threading;
using Greenshot.Editor.Drawing;
using Greenshot.Editor.Drawing.Fields;
using Greenshot.Editor.Helpers;
using static Greenshot.Editor.Drawing.FilterContainer;

namespace Greenshot.Editor.Forms
{
    public partial class ImageEditorForm
    {
        private static bool SensitiveEnglish => Texts.CurrentCulture?.TwoLetterISOLanguageName == "en";
        private static string SensitiveText(string korean, string english) => SensitiveEnglish ? english : korean;
        private static string SensitiveTitle => SensitiveText("민감정보 자동 가리기", "Hide sensitive information");

        private bool _sensitiveRunning;

        private void ObfuscateSensitiveInfo()
        {
            // 왕캡: a second click while the text is still recognized would cover everything twice
            if (_sensitiveRunning)
            {
                ShowRibbonStatus(SensitiveTitle + SensitiveText(": 아직 글자를 인식하는 중이에요. 잠시만 기다려 주세요.", ": Recognizing text. Please wait."));
                return;
            }

            AsyncCommand.Run(ObfuscateSensitiveInfoAsync, "Obfuscate sensitive info");
        }

        /// <summary>
        /// 왕샷: OCR of the image, then every phone number, e-mail address, resident registration number and card number is pixelated.
        /// 왕캡: the progress and the result are shown in the status bar (no dialog to close); a failure still gets a dialog.
        /// </summary>
        private async System.Threading.Tasks.Task ObfuscateSensitiveInfoAsync()
        {
            if (_surface == null)
            {
                return;
            }

            var surface = _surface;
            var image = surface.Image;
            List<IOcrLineFeature> ocrLines;
            _sensitiveRunning = true;
            ShowRibbonStatus(SensitiveTitle + SensitiveText(": 글자를 인식하는 중이에요…", ": Recognizing text…"));
            Cursor = Cursors.WaitCursor;
            try
            {
                ocrLines = await surface.RecognizeTextAsync();
            }
            catch (Exception ex)
            {
                ShowRibbonStatus(SensitiveTitle + ": " + Texts.Editor.ObfuscateTextOcrFailed, isError: true);
                MessageBox.Show(this, Texts.Editor.ObfuscateTextOcrFailed + ": " + ex.Message, SensitiveTitle, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            finally
            {
                Cursor = Cursors.Default;
                _sensitiveRunning = false;
            }

            if (!ReferenceEquals(surface, _surface) || surface.IsDisposed || !ReferenceEquals(image, surface.Image))
            {
                // The tab was changed or closed meanwhile, its image is not touched
                return;
            }

            if (ocrLines == null)
            {
                ShowRibbonStatus(SensitiveTitle + ": " + Texts.Editor.ObfuscateTextNoOcrProvider, isError: true);
                MessageBox.Show(this, Texts.Editor.ObfuscateTextNoOcrProvider, SensitiveTitle, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            List<(Dapplo.Windows.Common.Structs.NativeRect Bounds, int TextHeight)> areas;
            try
            {
                areas = SensitiveInfoMatcher.FindAreas(ocrLines);
            }
            catch (Exception ex)
            {
                Log.Warn("The search for personal data failed", ex);
                ShowRibbonStatus(SensitiveTitle + SensitiveText(": 글자를 분석하지 못했어요. 바뀐 곳은 없어요.", ": Could not analyze the text. No changes made."), isError: true);
                return;
            }

            if (areas.Count == 0)
            {
                ShowRibbonStatus(SensitiveTitle + SensitiveText(": 배경 이미지에서 민감정보를 찾지 못했어요. 추가한 주석은 검사하지 않아요.",
                    ": No sensitive information found in the background image. Annotations are excluded."));
                return;
            }

            using var review = new Form
            {
                Text = SensitiveTitle,
                StartPosition = FormStartPosition.CenterParent,
                ClientSize = new Size(500, 310),
                MinimizeBox = false,
                MaximizeBox = false
            };
            var candidates = new CheckedListBox { Dock = DockStyle.Fill, CheckOnClick = true };
            var preview = new PictureBox { Dock = DockStyle.Right, Width = 220, SizeMode = PictureBoxSizeMode.Zoom };
            using var previewImage = new Bitmap(220, 180);
            preview.Image = previewImage;
            for (int index = 0; index < areas.Count; index++)
            {
                var bounds = areas[index].Bounds;
                candidates.Items.Add($"{index + 1}. X: {bounds.Left}, Y: {bounds.Top} — {bounds.Width} × {bounds.Height}", true);
            }
            candidates.SelectedIndexChanged += (_, _) =>
            {
                if (candidates.SelectedIndex < 0)
                {
                    return;
                }

                var bounds = areas[candidates.SelectedIndex].Bounds;
                var region = Rectangle.Intersect(new Rectangle(0, 0, image.Width, image.Height),
                    new Rectangle(bounds.Left, bounds.Top, bounds.Width, bounds.Height));
                using var graphics = Graphics.FromImage(previewImage);
                graphics.Clear(SystemColors.Window);
                if (!region.IsEmpty)
                {
                    float scale = Math.Min((float)previewImage.Width / region.Width, (float)previewImage.Height / region.Height);
                    graphics.DrawImage(image, new RectangleF(0, 0, region.Width * scale, region.Height * scale),
                        region, GraphicsUnit.Pixel);
                }
                preview.Invalidate();
            };
            candidates.SelectedIndex = 0;
            var scope = new Label
            {
                Text = SensitiveText($"배경 이미지에서 {areas.Count}곳을 찾았어요. 편집기에서 추가한 주석은 검사하지 않아요.",
                    $"Found {areas.Count} candidates in the background image. Annotations are excluded."),
                Dock = DockStyle.Top,
                Height = 40
            };
            var buttons = new FlowLayoutPanel { Dock = DockStyle.Bottom, FlowDirection = FlowDirection.RightToLeft, Height = 40 };
            var cancel = new Button { Text = SensitiveText("취소", "Cancel"), DialogResult = DialogResult.Cancel };
            var apply = new Button { Text = SensitiveText("적용", "Apply"), DialogResult = DialogResult.OK };
            buttons.Controls.Add(cancel);
            buttons.Controls.Add(apply);
            review.Controls.Add(candidates);
            review.Controls.Add(preview);
            review.Controls.Add(scope);
            review.Controls.Add(buttons);
            review.AcceptButton = apply;
            review.CancelButton = cancel;
            if (review.ShowDialog(this) != DialogResult.OK || candidates.CheckedIndices.Count == 0)
            {
                ShowRibbonStatus(SensitiveTitle + SensitiveText(": 바뀐 곳은 없어요.", ": No changes made."));
                return;
            }

            var containers = new DrawableContainerList();
            foreach (int index in candidates.CheckedIndices)
            {
                var (bounds, textHeight) = areas[index];
                var container = new ObfuscateContainer(surface);
                container.SetFieldValue(FieldType.PREPARED_FILTER_OBFUSCATE, PreparedFilter.PIXELIZE);
                ObfuscationStrength.FitToText(container, textHeight, 30, 30);
                // A little room around the text, so the edges of the letters are covered
                int pad = Math.Max(2, bounds.Height / 6);
                container.Left = bounds.Left - pad;
                container.Top = bounds.Top - pad;
                container.Width = bounds.Width + pad * 2;
                container.Height = bounds.Height + pad * 2;
                containers.Add(container);
            }

            surface.AddElements(containers, true);
            ShowRibbonStatus(SensitiveTitle + SensitiveText(
                $": {candidates.CheckedIndices.Count}곳을 가렸어요. 놓친 곳이 없는지 꼭 확인해 주세요 (Ctrl+Z로 되돌리기).",
                $": Hid {candidates.CheckedIndices.Count} areas. Check for missed information (Ctrl+Z to undo)."));
        }
    }
}
