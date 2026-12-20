using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;
using System.Windows.Shapes;
using System.Windows.Threading;
using Forms = System.Windows.Forms;
using Drawing = System.Drawing;

namespace ThinkTX16TControl
{
    public class UiPalette
    {
        public SolidColorBrush WindowBg;
        public SolidColorBrush WindowBorder;
        public SolidColorBrush CardBg;
        public SolidColorBrush CardBorder;
        public SolidColorBrush SubtleBg;
        public SolidColorBrush BtnBg;
        public SolidColorBrush BtnHover;
        public SolidColorBrush BtnBorder;
        public SolidColorBrush TrackBg;
        public SolidColorBrush TextPrimary;
        public SolidColorBrush TextSecondary;
        public SolidColorBrush TextMuted;
        public SolidColorBrush Accent;
        public SolidColorBrush AccentHover;
        public SolidColorBrush AccentSoft;
        public SolidColorBrush AccentText;
        public SolidColorBrush ThinkRed;
        public SolidColorBrush Emerald;
        public SolidColorBrush EmeraldSoft;
        public SolidColorBrush DangerSoft;

        public static SolidColorBrush Brush(string hex)
        {
            var b = (SolidColorBrush)new BrushConverter().ConvertFromString(hex);
            b.Freeze();
            return b;
        }

        public static readonly UiPalette Light = new UiPalette
        {
            WindowBg = Brush("#F4F6FB"),
            WindowBorder = Brush("#CBD5E1"),
            CardBg = Brush("#FFFFFF"),
            CardBorder = Brush("#E2E8F0"),
            SubtleBg = Brush("#EEF2F8"),
            BtnBg = Brush("#F8FAFC"),
            BtnHover = Brush("#EFF4FB"),
            BtnBorder = Brush("#CBD5E1"),
            TrackBg = Brush("#E2E8F0"),
            TextPrimary = Brush("#0F172A"),
            TextSecondary = Brush("#475569"),
            TextMuted = Brush("#64748B"),
            Accent = Brush("#2563EB"),
            AccentHover = Brush("#1D4ED8"),
            AccentSoft = Brush("#DBEAFE"),
            AccentText = Brush("#1D4ED8"),
            ThinkRed = Brush("#E11D48"),
            Emerald = Brush("#059669"),
            EmeraldSoft = Brush("#D1FAE5"),
            DangerSoft = Brush("#FFE4E6")
        };

        public static readonly UiPalette Dark = new UiPalette
        {
            WindowBg = Brush("#0F172A"),
            WindowBorder = Brush("#334155"),
            CardBg = Brush("#1E293B"),
            CardBorder = Brush("#334155"),
            SubtleBg = Brush("#0B1120"),
            BtnBg = Brush("#263349"),
            BtnHover = Brush("#334155"),
            BtnBorder = Brush("#475569"),
            TrackBg = Brush("#334155"),
            TextPrimary = Brush("#F8FAFC"),
            TextSecondary = Brush("#CBD5E1"),
            TextMuted = Brush("#94A3B8"),
            Accent = Brush("#3B82F6"),
            AccentHover = Brush("#2563EB"),
            AccentSoft = Brush("#1E3A8A"),
            AccentText = Brush("#93C5FD"),
            ThinkRed = Brush("#F43F5E"),
            Emerald = Brush("#10B981"),
            EmeraldSoft = Brush("#064E3B"),
            DangerSoft = Brush("#4C0519")
        };
    }

    internal static class VectorIcons
    {
        public const string Sun = "M12,7 A5,5 0 1,1 7,12 A5,5 0 0,1 12,7 Z M12,1 L12,3 M12,21 L12,23 M4.22,4.22 L5.64,5.64 M18.36,18.36 L19.78,19.78 M1,12 L3,12 M21,12 L23,12 M4.22,19.78 L5.64,18.36 M18.36,5.64 L19.78,4.22";
        public const string Contrast = "M12,3 A9,9 0 1,0 21,12 A9,9 0 0,0 12,3 Z M12,5 L12,19 A7,7 0 0,1 12,5 Z";
        public const string Speaker = "M11,5 L6,9 L2,9 L2,15 L6,15 L11,19 L11,5 Z M15.54,8.46 A5,5 0 0,1 15.54,15.54 M19.07,4.93 A10,10 0 0,1 19.07,19.07";
        public const string Wave = "M3,12 L6,12 L9,4 L15,20 L18,12 L21,12";
        public const string Bolt = "M13,2 L4,14 L11,14 L10,22 L20,10 L13,10 L13,2 Z";
        public const string Display = "M3,4 L21,4 L21,16 L3,16 Z M8,20 L16,20 M12,16 L12,20";
        public const string Rotate = "M16,3 L21,3 L21,8 M21,3 L14,10 M8,21 L3,21 L3,16 M3,21 L10,14";
        public const string Palette = "M12,3 A9,9 0 0,0 3,12 A9,9 0 0,0 12,21 A1.5,1.5 0 0,0 13.5,19.5 C13.5,19.1 13.35,18.75 13.1,18.5 C12.85,18.2 12.7,17.85 12.7,17.5 A1.5,1.5 0 0,1 14.2,16 L16,16 A5,5 0 0,0 21,11 C21,6.58 16.97,3 12,3 Z";
        public const string Pin = "M16,3 L21,8 L19,10 L17.5,8.5 L13,13 L13,17 L11,19 L7.5,15.5 L3,20 L4,21 L8.5,16.5 L5,13 L7,11 L11,11 L15.5,6.5 L14,5 Z";
        public const string Globe = "M12,2 A10,10 0 1,0 22,12 A10,10 0 0,0 12,2 Z M2,12 L22,12 M12,2 A15,15 0 0,1 16,12 A15,15 0 0,1 12,22 A15,15 0 0,1 8,12 A15,15 0 0,1 12,2 Z";
        public const string Moon = "M21,12.79 A9,9 0 1,1 11.21,3 A7,7 0 0,0 21,12.79 Z";
        public const string Refresh = "M21,4 L21,10 L15,10 M3,20 L3,14 L9,14 M4.5,9 A9,9 0 0,1 19,7.5 L21,10 M19.5,15 A9,9 0 0,1 5,16.5 L3,14";
        public const string Power = "M12,2 L12,12 M18.36,6.64 A9,9 0 1,1 5.64,6.64";
        public const string Lock = "M5,11 L19,11 L19,21 L5,21 Z M8,11 L8,7 A4,4 0 0,1 16,7 L16,11";
        public const string Touch = "M12,12 m-3,0 a3,3 0 1,0 6,0 a3,3 0 1,0 -6,0 M12,4 A8,8 0 0,1 20,12 M4,12 A8,8 0 0,1 12,4 M12,15 L12,21";
        public const string ChevronDown = "M6,9 L12,15 L18,9";
        public const string Close = "M6,6 L18,18 M18,6 L6,18";
        public const string Check = "M5,12.5 L10,17.5 L19,7";

        public static Viewbox Make(string pathData, Brush stroke, double size = 14, double thickness = 1.8)
        {
            var path = new Path
            {
                Data = Geometry.Parse(pathData),
                Stroke = stroke,
                StrokeThickness = thickness,
                StrokeStartLineCap = PenLineCap.Round,
                StrokeEndLineCap = PenLineCap.Round,
                StrokeLineJoin = PenLineJoin.Round,
                Width = 24,
                Height = 24
            };
            return new Viewbox
            {
                Width = size,
                Height = size,
                Child = path,
                VerticalAlignment = VerticalAlignment.Center
            };
        }
    }

    /// <summary>
    /// Proper WPF Button control with reliable Click (mouse + touchscreen), hover & press visual states.
    /// </summary>
    public class StudioButton : Button
    {
        private Border _border;
        private TextBlock _labelBlock;
        private bool _isSelected;
        private bool _isPrimary;
        private bool _isDanger;
        private UiPalette _palette = UiPalette.Light;

        public StudioButton(string text, Action onClick, string iconData = null, bool primary = false, bool danger = false)
        {
            _isPrimary = primary;
            _isDanger = danger;
            Focusable = false;
            Cursor = Cursors.Hand;
            Background = Brushes.Transparent;
            BorderThickness = new Thickness(0);
            Padding = new Thickness(0);

            var template = new ControlTemplate(typeof(Button));
            var presenter = new FrameworkElementFactory(typeof(ContentPresenter));
            template.VisualTree = presenter;
            Template = template;

            var row = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };

            if (!string.IsNullOrEmpty(iconData))
            {
                var icon = VectorIcons.Make(iconData, primary ? Brushes.White : _palette.TextSecondary, 13, 1.9);
                icon.Margin = new Thickness(0, 0, string.IsNullOrEmpty(text) ? 0 : 5, 0);
                row.Children.Add(icon);
            }

            _labelBlock = new TextBlock
            {
                Text = text ?? "",
                FontSize = 12,
                FontWeight = primary ? FontWeights.SemiBold : FontWeights.Medium,
                VerticalAlignment = VerticalAlignment.Center
            };
            if (!string.IsNullOrEmpty(text))
            {
                row.Children.Add(_labelBlock);
            }

            _border = new Border
            {
                CornerRadius = new CornerRadius(7),
                BorderThickness = new Thickness(1),
                Padding = new Thickness(10, 6, 10, 6),
                Child = row
            };

            Content = _border;

            MouseEnter += (s, e) => RefreshVisual(true, false);
            MouseLeave += (s, e) => RefreshVisual(false, false);
            PreviewMouseLeftButtonDown += (s, e) => RefreshVisual(true, true);
            PreviewMouseLeftButtonUp += (s, e) => RefreshVisual(IsMouseOver, false);

            if (onClick != null)
            {
                Click += (s, e) =>
                {
                    e.Handled = true;
                    onClick();
                };
            }

            RefreshVisual(false, false);
        }

        public Border InnerBorder { get { return _border; } }

        public void SetText(string text)
        {
            if (_labelBlock != null) _labelBlock.Text = text;
        }

        public void SetSelected(bool selected)
        {
            _isSelected = selected;
            RefreshVisual(IsMouseOver, false);
        }

        public void ApplyPalette(UiPalette palette)
        {
            _palette = palette;
            RefreshVisual(IsMouseOver, false);
        }

        private void RefreshVisual(bool hover, bool pressed)
        {
            if (_border == null) return;

            Brush fg;
            if (_isPrimary)
            {
                _border.Background = hover ? _palette.AccentHover : _palette.Accent;
                _border.BorderBrush = hover ? _palette.AccentHover : _palette.Accent;
                fg = Brushes.White;
            }
            else if (_isSelected)
            {
                _border.Background = _palette.AccentSoft;
                _border.BorderBrush = _palette.Accent;
                fg = _palette.AccentText;
                if (_labelBlock != null) _labelBlock.FontWeight = FontWeights.SemiBold;
            }
            else if (_isDanger && hover)
            {
                _border.Background = _palette.DangerSoft;
                _border.BorderBrush = _palette.ThinkRed;
                fg = _palette.ThinkRed;
            }
            else
            {
                _border.Background = hover ? _palette.BtnHover : _palette.BtnBg;
                _border.BorderBrush = hover ? _palette.Accent : _palette.BtnBorder;
                fg = _palette.TextPrimary;
                if (_labelBlock != null) _labelBlock.FontWeight = FontWeights.Medium;
            }

            if (pressed)
            {
                _border.Opacity = 0.82;
            }
            else
            {
                _border.Opacity = 1.0;
            }

            if (_labelBlock != null) _labelBlock.Foreground = fg;

            // Update vector icon stroke if present
            var sp = _border.Child as StackPanel;
            if (sp != null && sp.Children.Count > 0)
            {
                var vb = sp.Children[0] as Viewbox;
                if (vb != null && vb.Child is Path)
                {
                    ((Path)vb.Child).Stroke = fg;
                }
            }
        }
    }

    /// <summary>
    /// Theme-aware rounded dropdown matching StudioButton / StudioSliderCard in both Light and Dark modes.
    /// </summary>
    internal sealed class StudioDropdown : Border
    {
        private sealed class RowRef
        {
            public string Key;
            public string Label;
            public Border RowBorder;
            public TextBlock LabelText;
            public Viewbox CheckIcon;
            public bool Hovered;
        }

        private UiPalette _palette = UiPalette.Light;
        private bool _hovered;
        private bool _isOpen;
        private DateTime _lastClosedUtc = DateTime.MinValue;

        private readonly TextBlock _selectedText;
        private readonly Viewbox _chevronIcon;
        private readonly Popup _popup;
        private readonly Border _popupBorder;
        private readonly StackPanel _itemsPanel;

        private readonly List<KeyValuePair<string, string>> _items = new List<KeyValuePair<string, string>>();
        private readonly List<RowRef> _rows = new List<RowRef>();
        private string _selectedKey = "";

        public event Action<string, string> SelectionChanged;

        public StudioDropdown()
        {
            CornerRadius = new CornerRadius(9);
            BorderThickness = new Thickness(1);
            Padding = new Thickness(11, 7, 10, 7);
            Cursor = Cursors.Hand;
            SnapsToDevicePixels = true;

            var grid = new Grid();
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            _selectedText = new TextBlock
            {
                Text = "请选择...",
                FontSize = 12,
                TextTrimming = TextTrimming.CharacterEllipsis,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 0, 8, 0)
            };
            Grid.SetColumn(_selectedText, 0);
            grid.Children.Add(_selectedText);

            _chevronIcon = VectorIcons.Make(VectorIcons.ChevronDown, _palette.TextMuted, 13, 2.0);
            _chevronIcon.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(_chevronIcon, 1);
            grid.Children.Add(_chevronIcon);

            Child = grid;

            _itemsPanel = new StackPanel();
            var scroll = new ScrollViewer
            {
                MaxHeight = 230,
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
                Content = _itemsPanel
            };

            _popupBorder = new Border
            {
                CornerRadius = new CornerRadius(10),
                BorderThickness = new Thickness(1),
                Padding = new Thickness(5),
                Margin = new Thickness(6, 2, 6, 10),
                SnapsToDevicePixels = true,
                Child = scroll,
                Effect = new DropShadowEffect
                {
                    Color = Colors.Black,
                    BlurRadius = 16,
                    ShadowDepth = 4,
                    Opacity = 0.25
                }
            };

            _popup = new Popup
            {
                AllowsTransparency = true,
                StaysOpen = false,
                Placement = PlacementMode.Bottom,
                VerticalOffset = 4,
                HorizontalOffset = -6,
                PlacementTarget = this,
                PopupAnimation = PopupAnimation.Fade,
                Child = _popupBorder
            };

            _popup.Closed += (s, e) =>
            {
                _isOpen = false;
                _lastClosedUtc = DateTime.UtcNow;
                RefreshVisual();
            };

            MouseEnter += (s, e) => { _hovered = true; RefreshVisual(); };
            MouseLeave += (s, e) => { _hovered = false; RefreshVisual(); };
            MouseLeftButtonUp += (s, e) =>
            {
                e.Handled = true;
                if (_isOpen)
                {
                    _popup.IsOpen = false;
                    return;
                }
                if ((DateTime.UtcNow - _lastClosedUtc).TotalMilliseconds < 180) return;
                if (_items.Count == 0) return;
                _popupBorder.Width = Math.Max(ActualWidth, 180);
                RefreshRows();
                _isOpen = true;
                _popup.IsOpen = true;
                RefreshVisual();
            };

            RefreshVisual();
        }

        public void SetItems(IEnumerable<KeyValuePair<string, string>> items, string selectedKey)
        {
            _items.Clear();
            if (items != null)
            {
                _items.AddRange(items);
            }
            if (selectedKey != null) _selectedKey = selectedKey;
            RebuildRows();
            UpdateSelectedLabel();
            RefreshRows();
        }

        public void SetSelectedKey(string key)
        {
            _selectedKey = key ?? "";
            UpdateSelectedLabel();
            RefreshRows();
        }

        public void CloseDropDown()
        {
            if (_popup.IsOpen) _popup.IsOpen = false;
        }

        public void ApplyPalette(UiPalette p)
        {
            _palette = p;
            RefreshVisual();
            RefreshRows();
        }

        private void UpdateSelectedLabel()
        {
            foreach (var kv in _items)
            {
                if (string.Equals(kv.Key, _selectedKey, StringComparison.OrdinalIgnoreCase))
                {
                    _selectedText.Text = kv.Value;
                    return;
                }
            }
            _selectedText.Text = _items.Count > 0 ? _items[0].Value : "暂无可选项";
        }

        private void RebuildRows()
        {
            _itemsPanel.Children.Clear();
            _rows.Clear();

            foreach (var kv in _items)
            {
                string key = kv.Key;
                string label = kv.Value;

                var rowBorder = new Border
                {
                    CornerRadius = new CornerRadius(7),
                    Padding = new Thickness(9, 6, 9, 6),
                    Margin = new Thickness(0, 1, 0, 1),
                    Cursor = Cursors.Hand,
                    SnapsToDevicePixels = true
                };

                var rowGrid = new Grid();
                rowGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                rowGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

                var tb = new TextBlock
                {
                    Text = label,
                    FontSize = 12,
                    TextTrimming = TextTrimming.CharacterEllipsis,
                    VerticalAlignment = VerticalAlignment.Center,
                    Margin = new Thickness(0, 0, 8, 0)
                };
                Grid.SetColumn(tb, 0);
                rowGrid.Children.Add(tb);

                var check = VectorIcons.Make(VectorIcons.Check, _palette.Accent, 12, 2.2);
                check.VerticalAlignment = VerticalAlignment.Center;
                check.Visibility = Visibility.Collapsed;
                Grid.SetColumn(check, 1);
                rowGrid.Children.Add(check);

                rowBorder.Child = rowGrid;

                var rowRef = new RowRef
                {
                    Key = key,
                    Label = label,
                    RowBorder = rowBorder,
                    LabelText = tb,
                    CheckIcon = check
                };
                _rows.Add(rowRef);

                rowBorder.MouseEnter += (s, e) => { rowRef.Hovered = true; ApplyRowStyle(rowRef); };
                rowBorder.MouseLeave += (s, e) => { rowRef.Hovered = false; ApplyRowStyle(rowRef); };
                rowBorder.MouseLeftButtonUp += (s, e) =>
                {
                    e.Handled = true;
                    _selectedKey = key;
                    _selectedText.Text = label;
                    RefreshRows();
                    _popup.IsOpen = false;
                    var handler = SelectionChanged;
                    if (handler != null) handler(key, label);
                };

                _itemsPanel.Children.Add(rowBorder);
            }
        }

        private void RefreshVisual()
        {
            var p = _palette;
            Background = _isOpen ? p.BtnHover : (_hovered ? p.BtnHover : p.BtnBg);
            BorderBrush = _isOpen ? p.Accent : (_hovered ? p.Accent : p.BtnBorder);
            _selectedText.Foreground = p.TextPrimary;

            var chevronPath = _chevronIcon.Child as Path;
            if (chevronPath != null) chevronPath.Stroke = _isOpen ? p.Accent : p.TextMuted;

            _popupBorder.Background = p.CardBg;
            _popupBorder.BorderBrush = p.CardBorder;
        }

        private void RefreshRows()
        {
            foreach (var r in _rows) ApplyRowStyle(r);
        }

        private void ApplyRowStyle(RowRef r)
        {
            var p = _palette;
            bool selected = string.Equals(r.Key, _selectedKey, StringComparison.OrdinalIgnoreCase);
            if (selected)
            {
                r.RowBorder.Background = p.AccentSoft;
                r.LabelText.Foreground = p.AccentText;
                r.LabelText.FontWeight = FontWeights.SemiBold;
                r.CheckIcon.Visibility = Visibility.Visible;
            }
            else
            {
                r.RowBorder.Background = r.Hovered ? p.BtnHover : Brushes.Transparent;
                r.LabelText.Foreground = p.TextPrimary;
                r.LabelText.FontWeight = FontWeights.Normal;
                r.CheckIcon.Visibility = Visibility.Collapsed;
            }

            var checkPath = r.CheckIcon.Child as Path;
            if (checkPath != null) checkPath.Stroke = p.Accent;
        }
    }

    /// <summary>
    /// Precision Studio Slider card supporting click, drag, mouse-wheel, optional right button, and optional custom track color.
    /// </summary>
    public class StudioSliderCard : Border
    {
        private readonly Viewbox _iconBox;
        private readonly TextBlock _titleText;
        private readonly TextBlock _valText;
        private readonly Border _trackHit;
        private readonly Border _bgBar;
        private readonly Border _fillBar;
        private readonly Ellipse _thumb;
        private readonly Brush _customFill;

        private UiPalette _palette = UiPalette.Light;
        private int _min;
        private int _max;
        private int _value;
        private bool _dragging;
        private readonly string _suffix;

        public event Action<int> ValueCommitted;

        public StudioSliderCard(string iconPath, string title, int min = 0, int max = 100, string suffix = "%", FrameworkElement rightExtra = null, Brush customAccent = null)
        {
            _min = min;
            _max = max > min ? max : min + 1;
            _suffix = suffix;
            _customFill = customAccent;

            CornerRadius = new CornerRadius(10);
            BorderThickness = new Thickness(1);
            Padding = new Thickness(12, 9, 12, 10);
            Margin = new Thickness(0, 0, 0, 8);

            var stack = new StackPanel();

            var top = new Grid { Margin = new Thickness(0, 0, 0, 7) };
            top.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            top.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            top.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            var leftRow = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            if (!string.IsNullOrEmpty(iconPath))
            {
                _iconBox = VectorIcons.Make(iconPath, customAccent ?? _palette.Accent, 14, 1.9);
                _iconBox.Margin = new Thickness(0, 0, 7, 0);
                leftRow.Children.Add(_iconBox);
            }
            _titleText = new TextBlock
            {
                Text = title,
                FontSize = 12.5,
                FontWeight = FontWeights.SemiBold,
                VerticalAlignment = VerticalAlignment.Center
            };
            leftRow.Children.Add(_titleText);
            Grid.SetColumn(leftRow, 0);
            top.Children.Add(leftRow);

            if (rightExtra != null)
            {
                rightExtra.Margin = new Thickness(0, 0, 8, 0);
                Grid.SetColumn(rightExtra, 1);
                top.Children.Add(rightExtra);
            }

            _valText = new TextBlock
            {
                Text = "50" + _suffix,
                FontFamily = new FontFamily("Consolas, Microsoft YaHei UI"),
                FontSize = 12.5,
                FontWeight = FontWeights.Bold,
                MinWidth = 38,
                TextAlignment = TextAlignment.Right,
                VerticalAlignment = VerticalAlignment.Center
            };
            Grid.SetColumn(_valText, 2);
            top.Children.Add(_valText);
            stack.Children.Add(top);

            _trackHit = new Border
            {
                Height = 18,
                Background = Brushes.Transparent,
                Cursor = Cursors.Hand
            };

            var barGrid = new Grid { VerticalAlignment = VerticalAlignment.Center };
            _bgBar = new Border
            {
                Height = 6,
                CornerRadius = new CornerRadius(3),
                VerticalAlignment = VerticalAlignment.Center
            };
            barGrid.Children.Add(_bgBar);

            _fillBar = new Border
            {
                Height = 6,
                CornerRadius = new CornerRadius(3),
                HorizontalAlignment = HorizontalAlignment.Left,
                VerticalAlignment = VerticalAlignment.Center,
                Width = 0
            };
            barGrid.Children.Add(_fillBar);

            _thumb = new Ellipse
            {
                Width = 15,
                Height = 15,
                Fill = Brushes.White,
                StrokeThickness = 2.5,
                HorizontalAlignment = HorizontalAlignment.Left,
                VerticalAlignment = VerticalAlignment.Center,
                IsHitTestVisible = false,
                Effect = new DropShadowEffect { Color = Colors.Black, BlurRadius = 4, ShadowDepth = 1, Opacity = 0.25 }
            };
            barGrid.Children.Add(_thumb);

            _trackHit.Child = barGrid;
            _trackHit.SizeChanged += (s, e) => UpdateBarGeometry();
            _trackHit.MouseLeftButtonDown += (s, e) =>
            {
                _dragging = true;
                _trackHit.CaptureMouse();
                SetFromMouseX(e.GetPosition(_trackHit).X);
                e.Handled = true;
            };
            _trackHit.MouseMove += (s, e) =>
            {
                if (_dragging) SetFromMouseX(e.GetPosition(_trackHit).X);
            };
            _trackHit.MouseLeftButtonUp += (s, e) =>
            {
                if (!_dragging) return;
                _dragging = false;
                _trackHit.ReleaseMouseCapture();
                SetFromMouseX(e.GetPosition(_trackHit).X);
                e.Handled = true;
            };
            MouseWheel += (s, e) =>
            {
                int step = (_max - _min) <= 10 ? 1 : 2;
                int next = Math.Max(_min, Math.Min(_max, _value + (e.Delta > 0 ? step : -step)));
                if (next != _value)
                {
                    _value = next;
                    _valText.Text = _value + _suffix;
                    UpdateBarGeometry();
                    if (ValueCommitted != null) ValueCommitted(_value);
                }
                e.Handled = true;
            };

            stack.Children.Add(_trackHit);
            Child = stack;

            ApplyPalette(UiPalette.Light);
        }

        public void SetTitle(string text)
        {
            _titleText.Text = text;
        }

        public void SetValue(int val, int max = -1)
        {
            if (max > _min) _max = max;
            if (_dragging) return;
            _value = Math.Max(_min, Math.Min(_max, val));
            _valText.Text = _value + _suffix;
            UpdateBarGeometry();
        }

        public void ApplyPalette(UiPalette p)
        {
            _palette = p;
            Background = p.CardBg;
            BorderBrush = p.CardBorder;
            _titleText.Foreground = p.TextPrimary;
            _valText.Foreground = p.Accent;
            _bgBar.Background = p.TrackBg;

            Brush accent = _customFill ?? p.Accent;
            _fillBar.Background = accent;
            _thumb.Stroke = accent;
            if (_iconBox != null && _iconBox.Child is Path)
            {
                ((Path)_iconBox.Child).Stroke = accent;
            }
        }

        private void SetFromMouseX(double x)
        {
            double w = _trackHit.ActualWidth;
            if (w <= 1) return;
            double ratio = Math.Max(0.0, Math.Min(1.0, x / w));
            int next = (int)Math.Round(_min + ratio * (_max - _min));
            if (next != _value)
            {
                _value = next;
                _valText.Text = _value + _suffix;
                UpdateBarGeometry();
                if (ValueCommitted != null) ValueCommitted(_value);
            }
            else
            {
                UpdateBarGeometry();
            }
        }

        private void UpdateBarGeometry()
        {
            double w = _trackHit.ActualWidth;
            if (w <= 1) return;
            double ratio = (_max > _min) ? (double)(_value - _min) / (_max - _min) : 0.0;
            ratio = Math.Max(0.0, Math.Min(1.0, ratio));
            double px = ratio * w;
            _fillBar.Width = px;
            double tx = Math.Max(0, Math.Min(w - _thumb.Width, px - _thumb.Width / 2.0));
            _thumb.Margin = new Thickness(tx, 0, 0, 0);
        }
    }

    /// <summary>
    /// Click-through software extra dimmer & warm low-blue-light filter overlay positioned on the active monitor.
    /// </summary>
    public class ScreenFilterOverlayWindow : Window
    {
        [DllImport("user32.dll")]
        private static extern int GetWindowLong(IntPtr hwnd, int index);
        [DllImport("user32.dll")]
        private static extern int SetWindowLong(IntPtr hwnd, int index, int newStyle);

        private const int GWL_EXSTYLE = -20;
        private const int WS_EX_TRANSPARENT = 0x00000020;
        private const int WS_EX_TOOLWINDOW = 0x00000080;
        private const int WS_EX_NOACTIVATE = 0x08000000;

        private readonly Grid _layerGrid;
        private readonly Border _dimLayer;
        private readonly Border _warmLayer;

        public ScreenFilterOverlayWindow()
        {
            WindowStyle = WindowStyle.None;
            AllowsTransparency = true;
            Background = Brushes.Transparent;
            Topmost = true;
            ShowInTaskbar = false;
            ShowActivated = false;
            Focusable = false;
            ResizeMode = ResizeMode.NoResize;

            _layerGrid = new Grid { IsHitTestVisible = false };
            _dimLayer = new Border { Background = Brushes.Black, Opacity = 0.0, IsHitTestVisible = false };
            _warmLayer = new Border { Background = UiPalette.Brush("#FF8A1E"), Opacity = 0.0, IsHitTestVisible = false };
            _layerGrid.Children.Add(_warmLayer);
            _layerGrid.Children.Add(_dimLayer);
            Content = _layerGrid;
        }

        protected override void OnSourceInitialized(EventArgs e)
        {
            base.OnSourceInitialized(e);
            var hwnd = new WindowInteropHelper(this).Handle;
            int exStyle = GetWindowLong(hwnd, GWL_EXSTYLE);
            SetWindowLong(hwnd, GWL_EXSTYLE, exStyle | WS_EX_TRANSPARENT | WS_EX_TOOLWINDOW | WS_EX_NOACTIVATE);
        }

        public void ApplyOverlay(int dimmerPercent, int warmPercent, HardwareController.RECT bounds)
        {
            if (dimmerPercent <= 0 && warmPercent <= 0)
            {
                if (IsVisible) Hide();
                return;
            }

            if (!IsVisible) Show();

            var source = PresentationSource.FromVisual(this);
            double dpiX = 1.0, dpiY = 1.0;
            if (source != null && source.CompositionTarget != null)
            {
                dpiX = source.CompositionTarget.TransformFromDevice.M11;
                dpiY = source.CompositionTarget.TransformFromDevice.M22;
            }

            Left = bounds.left * dpiX;
            Top = bounds.top * dpiY;
            Width = Math.Max(100, (bounds.right - bounds.left) * dpiX);
            Height = Math.Max(100, (bounds.bottom - bounds.top) * dpiY);

            _dimLayer.Opacity = Math.Max(0.0, Math.Min(0.75, dimmerPercent / 100.0));
            _warmLayer.Opacity = Math.Max(0.0, Math.Min(0.38, (warmPercent / 100.0) * 0.52));
        }
    }

    /// <summary>
    /// Non-activating HUD OSD Toast when global hotkeys trigger.
    /// </summary>
    public class HudOverlayWindow : Window
    {
        [DllImport("user32.dll")]
        private static extern int GetWindowLong(IntPtr hwnd, int index);
        [DllImport("user32.dll")]
        private static extern int SetWindowLong(IntPtr hwnd, int index, int newStyle);

        private const int GWL_EXSTYLE = -20;
        private const int WS_EX_TRANSPARENT = 0x00000020;
        private const int WS_EX_TOOLWINDOW = 0x00000080;
        private const int WS_EX_NOACTIVATE = 0x08000000;

        private readonly TextBlock _titleBlock;
        private readonly TextBlock _valBlock;
        private readonly Border _progressFill;
        private readonly Border _progressTrack;
        private readonly DispatcherTimer _hideTimer;

        public HudOverlayWindow()
        {
            WindowStyle = WindowStyle.None;
            AllowsTransparency = true;
            Background = Brushes.Transparent;
            Topmost = true;
            ShowInTaskbar = false;
            ShowActivated = false;
            Focusable = false;
            ResizeMode = ResizeMode.NoResize;
            Width = 310;
            Height = 76;

            var card = new Border
            {
                Margin = new Thickness(8),
                CornerRadius = new CornerRadius(12),
                Background = UiPalette.Brush("#F00F172A"),
                BorderBrush = UiPalette.Brush("#334155"),
                BorderThickness = new Thickness(1),
                Padding = new Thickness(16, 10, 16, 10),
                Effect = new DropShadowEffect { Color = Colors.Black, BlurRadius = 14, ShadowDepth = 3, Opacity = 0.5 }
            };

            var stack = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            var topGrid = new Grid { Margin = new Thickness(0, 0, 0, 8) };
            topGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            topGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            _titleBlock = new TextBlock
            {
                Text = "便携屏亮度",
                Foreground = Brushes.White,
                FontSize = 13,
                FontWeight = FontWeights.SemiBold,
                VerticalAlignment = VerticalAlignment.Center
            };
            Grid.SetColumn(_titleBlock, 0);
            topGrid.Children.Add(_titleBlock);

            _valBlock = new TextBlock
            {
                Text = "50%",
                Foreground = UiPalette.Brush("#60A5FA"),
                FontFamily = new FontFamily("Consolas, Microsoft YaHei UI"),
                FontSize = 13.5,
                FontWeight = FontWeights.Bold,
                VerticalAlignment = VerticalAlignment.Center
            };
            Grid.SetColumn(_valBlock, 1);
            topGrid.Children.Add(_valBlock);
            stack.Children.Add(topGrid);

            _progressTrack = new Border
            {
                Height = 5,
                CornerRadius = new CornerRadius(2.5),
                Background = UiPalette.Brush("#334155")
            };
            _progressFill = new Border
            {
                Height = 5,
                CornerRadius = new CornerRadius(2.5),
                Background = UiPalette.Brush("#3B82F6"),
                HorizontalAlignment = HorizontalAlignment.Left,
                Width = 120
            };
            _progressTrack.Child = _progressFill;
            stack.Children.Add(_progressTrack);

            card.Child = stack;
            Content = card;

            _hideTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(1400) };
            _hideTimer.Tick += (s, e) =>
            {
                _hideTimer.Stop();
                Hide();
            };
        }

        protected override void OnSourceInitialized(EventArgs e)
        {
            base.OnSourceInitialized(e);
            var hwnd = new WindowInteropHelper(this).Handle;
            int exStyle = GetWindowLong(hwnd, GWL_EXSTYLE);
            SetWindowLong(hwnd, GWL_EXSTYLE, exStyle | WS_EX_TRANSPARENT | WS_EX_TOOLWINDOW | WS_EX_NOACTIVATE);
        }

        public void ShowToast(string title, string valueLabel, double ratio, HardwareController.RECT monitorBounds)
        {
            _titleBlock.Text = title;
            _valBlock.Text = valueLabel;

            if (!IsVisible) Show();
            UpdateLayout();

            var source = PresentationSource.FromVisual(this);
            double dpiX = 1.0, dpiY = 1.0;
            if (source != null && source.CompositionTarget != null)
            {
                dpiX = source.CompositionTarget.TransformFromDevice.M11;
                dpiY = source.CompositionTarget.TransformFromDevice.M22;
            }

            double monLeft = monitorBounds.left * dpiX;
            double monWidth = (monitorBounds.right - monitorBounds.left) * dpiX;
            double monBottom = monitorBounds.bottom * dpiY;

            Left = monLeft + (monWidth - Width) / 2.0;
            Top = monBottom - Height - 68;

            double trackW = _progressTrack.ActualWidth > 10 ? _progressTrack.ActualWidth : 260;
            _progressFill.Width = Math.Max(0, Math.Min(1.0, ratio)) * trackW;

            _hideTimer.Stop();
            _hideTimer.Start();
        }
    }

    /// <summary>
    /// Full-featured 4-Tab Studio Control Center window with Light/Dark theme, Pin support, and full Display/DDC/Audio controls.
    /// </summary>
    public class StudioControlWindow : Window
    {
        private readonly HardwareController _controller;
        private readonly Action _openWebCallback;
        private UiPalette _palette = UiPalette.Light;
        private bool _isPinned;
        private bool _darkTheme;
        private int _activeTabIndex = 0;
        private DateTime _lastDeactivatedUtc = DateTime.MinValue;

        public DateTime LastDeactivatedUtc { get { return _lastDeactivatedUtc; } }

        // Shell elements
        private readonly Border _outerShell;
        private readonly Border _heroCard;
        private readonly TextBlock _modelTitle;
        private readonly TextBlock _statusSub;
        private readonly Border _onlineBadge;
        private readonly TextBlock _onlineBadgeText;

        private readonly StudioButton _themeBtn;
        private readonly StudioButton _pinBtn;
        private readonly StudioButton _webBtn;
        private readonly StudioButton _closeBtn;

        private readonly Border _tabBarCard;
        private readonly List<StudioButton> _tabButtons = new List<StudioButton>();
        private readonly List<StackPanel> _tabPages = new List<StackPanel>();

        // Toast bar
        private readonly Border _toastBanner;
        private readonly TextBlock _toastDetail;
        private readonly Ellipse _toastSwatch;
        private readonly TranslateTransform _toastShift = new TranslateTransform(0, -10);
        private int _toastGen;
        private readonly TextBlock _toastText;
        private readonly DispatcherTimer _toastTimer;

        // Tab 0: Quick Controls
        private readonly UniformGrid _presetGrid;
        private string _renderedPresetsSignature = "";
        private readonly Dictionary<string, StudioButton> _presetButtons = new Dictionary<string, StudioButton>();
        private readonly StudioSliderCard _briSlider;
        private readonly StudioSliderCard _conSlider;
        private readonly StudioSliderCard _hwVolSlider;
        private readonly StudioSliderCard _sysVolSlider;
        private readonly StudioButton _muteBtn;
        private readonly StudioSliderCard _dimmerSlider;
        private readonly StudioSliderCard _warmSlider;

        // Tab 1: Display, Refresh Rate, Resolution, Scaling, Orientation
        private readonly List<Border> _themedCards = new List<Border>();
        private readonly List<TextBlock> _sectionHeaders = new List<TextBlock>();
        private readonly WrapPanel _hzPanel;
        private string _renderedHzSignature = "";
        private readonly StudioDropdown _resCombo;
        private string _renderedResSignature = "";
        private readonly WrapPanel _dpiPanel;
        private string _renderedDpiSignature = "";
        private readonly Dictionary<int, StudioButton> _orientButtons = new Dictionary<int, StudioButton>();
        private readonly List<StudioButton> _allStaticButtons = new List<StudioButton>();

        // Tab 2: Color & Sharpness
        private readonly StudioSliderCard _gpuKelvinSlider;
        private readonly StudioSliderCard _gpuGammaSlider;
        private readonly Dictionary<int, StudioButton> _colorButtons = new Dictionary<int, StudioButton>();
        private readonly Dictionary<int, StudioButton> _sharpButtons = new Dictionary<int, StudioButton>();
        private readonly StudioSliderCard _rGainSlider;
        private readonly StudioSliderCard _gGainSlider;
        private readonly StudioSliderCard _bGainSlider;
        private readonly ScrollViewer _pageScroll;

        // Tab 3: Device & System
        private readonly StudioDropdown _audioCombo;
        private string _renderedAudioSignature = "";
        private readonly StudioButton _osdLockBtn;
        private readonly StudioButton _touchBtn;
        private readonly StudioDropdown _idleSleepCombo;
        private readonly StudioButton _sleepOnLockBtn;
        private readonly StudioButton _skipFullscreenBtn;
        private readonly StudioButton _hotkeyBtn;
        private readonly StudioButton _autoStartBtn;
        private readonly TextBlock _localUrlLabel;
        private readonly TextBlock _lanUrlLabel;
        private string _lanUrlValue = "";

        public StudioControlWindow(HardwareController controller, Action openWebCallback)
        {
            _controller = controller;
            _openWebCallback = openWebCallback;
            _isPinned = controller.Config.windowPinned;
            _darkTheme = controller.Config.darkTheme;
            _palette = _darkTheme ? UiPalette.Dark : UiPalette.Light;

            Title = "thinkplus TX16T 控制中心";
            WindowStyle = WindowStyle.None;
            AllowsTransparency = true;
            Background = Brushes.Transparent;
            Topmost = true;
            ShowInTaskbar = false;
            ResizeMode = ResizeMode.NoResize;
            Width = 472;
            SizeToContent = SizeToContent.Height;

            _outerShell = new Border
            {
                Margin = new Thickness(12),
                CornerRadius = new CornerRadius(16),
                BorderThickness = new Thickness(1),
                Padding = new Thickness(15, 13, 15, 13),
                Effect = new DropShadowEffect
                {
                    Color = Colors.Black,
                    BlurRadius = 22,
                    ShadowDepth = 5,
                    Opacity = 0.28
                }
            };

            var mainStack = new StackPanel();

            // 1. Two-Row Unclipped Title & Telemetry Bar (DragMove safely ignores button clicks!)
            var topBar = new Grid { Background = Brushes.Transparent };
            topBar.MouseLeftButtonDown += OnHeaderDragMouseDown;
            topBar.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            topBar.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            topBar.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            topBar.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            var titleRow = new DockPanel
            {
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 0, 10, 0),
                LastChildFill = true
            };
            var brandDot = new Ellipse
            {
                Width = 9,
                Height = 9,
                Fill = UiPalette.Brush("#E11D48"),
                Margin = new Thickness(0, 0, 8, 0),
                VerticalAlignment = VerticalAlignment.Center
            };
            DockPanel.SetDock(brandDot, Dock.Left);
            titleRow.Children.Add(brandDot);

            _modelTitle = new TextBlock
            {
                Text = "Lenovo TX16T",
                FontSize = 15.5,
                FontWeight = FontWeights.Bold,
                TextTrimming = TextTrimming.CharacterEllipsis,
                VerticalAlignment = VerticalAlignment.Center
            };
            titleRow.Children.Add(_modelTitle);
            Grid.SetRow(titleRow, 0);
            Grid.SetColumn(titleRow, 0);
            topBar.Children.Add(titleRow);

            var headerActions = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };

            _themeBtn = RegisterBtn(new StudioButton("", ToggleTheme, VectorIcons.Moon));
            _themeBtn.ToolTip = "切换亮色 / 深色界面主题";
            _themeBtn.InnerBorder.Padding = new Thickness(7, 6, 7, 6);
            _themeBtn.Margin = new Thickness(0, 0, 5, 0);
            headerActions.Children.Add(_themeBtn);

            _pinBtn = RegisterBtn(new StudioButton(_isPinned ? "已置顶" : "置顶", TogglePinned, VectorIcons.Pin));
            _pinBtn.SetSelected(_isPinned);
            _pinBtn.ToolTip = "固定窗口在桌面上，点击外部不自动收起";
            _pinBtn.Margin = new Thickness(0, 0, 5, 0);
            headerActions.Children.Add(_pinBtn);

            _webBtn = RegisterBtn(new StudioButton("网页版", () =>
            {
                if (_openWebCallback != null) _openWebCallback();
                ShowBanner("已在默认浏览器打开 Web 控制台");
            }, VectorIcons.Globe, primary: true));
            _webBtn.Margin = new Thickness(0, 0, 5, 0);
            headerActions.Children.Add(_webBtn);

            _closeBtn = RegisterBtn(new StudioButton("", () => Hide(), VectorIcons.Close));
            _closeBtn.ToolTip = "收起到右下角系统托盘";
            _closeBtn.InnerBorder.Padding = new Thickness(7, 6, 7, 6);
            headerActions.Children.Add(_closeBtn);

            Grid.SetRow(headerActions, 0);
            Grid.SetColumn(headerActions, 1);
            topBar.Children.Add(headerActions);

            // Row 1: Full-width status badge + display telemetry spanning both columns (never clipped by toolbar!)
            var statusRow = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 8, 0, 0)
            };

            _onlineBadgeText = new TextBlock
            {
                Text = "DDC 在线",
                FontSize = 10.5,
                FontWeight = FontWeights.SemiBold
            };
            _onlineBadge = new Border
            {
                CornerRadius = new CornerRadius(5),
                Padding = new Thickness(7, 1.5, 7, 1.5),
                Margin = new Thickness(0, 0, 8, 0),
                VerticalAlignment = VerticalAlignment.Center,
                Child = _onlineBadgeText
            };
            statusRow.Children.Add(_onlineBadge);

            _statusSub = new TextBlock
            {
                Text = "2560×1600 @60Hz · 缩放 150% · 横屏",
                FontSize = 11.5,
                VerticalAlignment = VerticalAlignment.Center
            };
            statusRow.Children.Add(_statusSub);

            Grid.SetRow(statusRow, 1);
            Grid.SetColumn(statusRow, 0);
            Grid.SetColumnSpan(statusRow, 2);
            topBar.Children.Add(statusRow);

            _heroCard = new Border
            {
                CornerRadius = new CornerRadius(11),
                BorderThickness = new Thickness(1),
                Padding = new Thickness(12, 10, 12, 10),
                Margin = new Thickness(0, 0, 0, 9),
                Child = topBar
            };
            mainStack.Children.Add(_heroCard);

            // 2. Segmented 4-Tab Bar
            var tabGrid = new UniformGrid { Columns = 4 };
            string[] tabNames = new[] { "常用调节", "显示与高刷", "色彩画质", "设备与系统" };
            for (int i = 0; i < tabNames.Length; i++)
            {
                int tabIdx = i;
                var tb = RegisterBtn(new StudioButton(tabNames[i], () => SwitchTab(tabIdx)));
                tb.Margin = new Thickness(i == 0 ? 0 : 2, 0, i == 3 ? 0 : 2, 0);
                _tabButtons.Add(tb);
                tabGrid.Children.Add(tb);
            }
            _tabBarCard = new Border
            {
                CornerRadius = new CornerRadius(9),
                Padding = new Thickness(4),
                Margin = new Thickness(0, 0, 0, 10),
                Child = tabGrid
            };
            mainStack.Children.Add(_tabBarCard);

            // ================= TAB 0: QUICK CONTROLS =================
            var page0 = new StackPanel();
            page0.Children.Add(MakeSectionLabel("一键情景模式"));
            _presetGrid = new UniformGrid { Columns = 2, Margin = new Thickness(0, 0, 0, 8) };
            page0.Children.Add(_presetGrid);

            _briSlider = new StudioSliderCard(VectorIcons.Sun, "屏幕硬件亮度", 0, 100, "%");
            _briSlider.ValueCommitted += v => _controller.SetVcp(HardwareController.VCP_BRIGHTNESS, v);
            page0.Children.Add(_briSlider);

            _conSlider = new StudioSliderCard(VectorIcons.Contrast, "画面对比度", 0, 100, "%");
            _conSlider.ValueCommitted += v => _controller.SetVcp(HardwareController.VCP_CONTRAST, v);
            page0.Children.Add(_conSlider);

            _hwVolSlider = new StudioSliderCard(VectorIcons.Speaker, "便携屏内置功放音量", 0, 100, "%");
            _hwVolSlider.ValueCommitted += v => _controller.SetVcp(HardwareController.VCP_SPEAKER_VOLUME, v);
            page0.Children.Add(_hwVolSlider);

            _muteBtn = RegisterBtn(new StudioButton("静音", () =>
            {
                var ep = _controller.ToggleMute("active");
                ShowBanner(ep != null && ep.muted ? "已静音音频输出" : "已恢复音频输出");
            }));
            _muteBtn.InnerBorder.Padding = new Thickness(8, 3, 8, 3);

            _sysVolSlider = new StudioSliderCard(VectorIcons.Wave, "Windows 系统音量 (TX16T)", 0, 100, "%", _muteBtn);
            _sysVolSlider.ValueCommitted += v => _controller.SetAudioVolume("active", v, null);
            page0.Children.Add(_sysVolSlider);

            _dimmerSlider = new StudioSliderCard(VectorIcons.Moon, "夜间极暗叠加遮罩 (突破 0% 最低亮度)", 0, 75, "%");
            _dimmerSlider.ValueCommitted += v => _controller.SetSoftwareOverlay(v, null);
            page0.Children.Add(_dimmerSlider);

            _warmSlider = new StudioSliderCard(VectorIcons.Palette, "软件防蓝光暖色滤镜", 0, 60, "%", null, UiPalette.Brush("#F59E0B"));
            _warmSlider.ValueCommitted += v => _controller.SetSoftwareOverlay(null, v);
            page0.Children.Add(_warmSlider);

            _tabPages.Add(page0);
            mainStack.Children.Add(page0);

            // ================= TAB 1: DISPLAY, REFRESH RATE, RESOLUTION, DPI, ROTATION =================
            var page1 = new StackPanel { Visibility = Visibility.Collapsed };

            // Refresh Rate Card
            var hzCard = MakeThemedCard();
            var hzStack = new StackPanel();
            hzStack.Children.Add(MakeCardTitle(VectorIcons.Bolt, "屏幕刷新率 (一键开启 120Hz 高刷)"));
            _hzPanel = new WrapPanel { Margin = new Thickness(0, 6, 0, 0) };
            hzStack.Children.Add(_hzPanel);
            hzCard.Child = hzStack;
            page1.Children.Add(hzCard);

            // Resolution Card
            var resCard = MakeThemedCard();
            var resStack = new StackPanel();
            resStack.Children.Add(MakeCardTitle(VectorIcons.Display, "屏幕分辨率切换"));
            _resCombo = new StudioDropdown
            {
                Margin = new Thickness(0, 8, 0, 0)
            };
            _resCombo.SelectionChanged += OnResolutionSelected;
            resStack.Children.Add(_resCombo);
            resCard.Child = resStack;
            page1.Children.Add(resCard);

            // DPI Scale Card
            var dpiCard = MakeThemedCard();
            var dpiStack = new StackPanel();
            dpiStack.Children.Add(MakeCardTitle(VectorIcons.Display, "Windows 界面缩放比例 (DPI)"));
            _dpiPanel = new WrapPanel { Margin = new Thickness(0, 6, 0, 0) };
            dpiStack.Children.Add(_dpiPanel);
            dpiCard.Child = dpiStack;
            page1.Children.Add(dpiCard);

            // Orientation Card
            var rotCard = MakeThemedCard();
            var rotStack = new StackPanel();
            rotStack.Children.Add(MakeCardTitle(VectorIcons.Rotate, "横竖屏旋转 (适配支架竖立阅读/写代码)"));
            var rotGrid = new UniformGrid { Columns = 4, Margin = new Thickness(0, 7, 0, 0) };
            var orientItems = new[]
            {
                Tuple.Create(0, "横屏 0°"),
                Tuple.Create(1, "竖屏 90°"),
                Tuple.Create(2, "翻转 180°"),
                Tuple.Create(3, "竖屏 270°")
            };
            foreach (var item in orientItems)
            {
                int code = item.Item1;
                var ob = RegisterBtn(new StudioButton(item.Item2, () =>
                {
                    string msg;
                    _controller.ApplyDisplayMode(null, null, null, code, out msg);
                    ShowBanner(msg);
                }));
                ob.Margin = new Thickness(2);
                _orientButtons[code] = ob;
                rotGrid.Children.Add(ob);
            }
            rotStack.Children.Add(rotGrid);
            rotCard.Child = rotStack;
            page1.Children.Add(rotCard);

            // Multi-Screen Projection Card
            var projCard = MakeThemedCard();
            var projStack = new StackPanel();
            projStack.Children.Add(MakeCardTitle(VectorIcons.Display, "多屏投影模式与系统设置"));
            var projGrid = new UniformGrid { Columns = 4, Margin = new Thickness(0, 7, 0, 6) };
            projGrid.Children.Add(WrapMargin(RegisterBtn(new StudioButton("扩展屏幕", () => { _controller.TriggerMonitorAction("proj_extend"); ShowBanner("已切换至扩展多屏模式"); }))));
            projGrid.Children.Add(WrapMargin(RegisterBtn(new StudioButton("复制屏幕", () => { _controller.TriggerMonitorAction("proj_clone"); ShowBanner("已切换至复制屏幕模式"); }))));
            projGrid.Children.Add(WrapMargin(RegisterBtn(new StudioButton("仅主屏幕", () => { _controller.TriggerMonitorAction("proj_internal"); ShowBanner("已切换至仅主屏幕"); }))));
            projGrid.Children.Add(WrapMargin(RegisterBtn(new StudioButton("仅副屏幕", () => { _controller.TriggerMonitorAction("proj_external"); ShowBanner("已切换至仅便携屏"); }))));
            projStack.Children.Add(projGrid);
            projStack.Children.Add(RegisterBtn(new StudioButton("打开 Windows 系统显示设置 ↗", () => _controller.TriggerMonitorAction("open_win_display"))));
            projCard.Child = projStack;
            page1.Children.Add(projCard);

            _tabPages.Add(page1);
            mainStack.Children.Add(page1);

            // ================= TAB 2: COLOR & IMAGE QUALITY =================
            var page2 = new StackPanel { Visibility = Visibility.Collapsed };

            page2.Children.Add(MakeSectionLabel("显卡硬件 LUT 实时增强 (拖动即刻生效 · 肉眼立竿见影)"));

            var resetLutBtn = RegisterBtn(new StudioButton("重置标准", () =>
            {
                _controller.SetGpuColorLut(null, null, reset: true);
                ShowBanner("已重置显卡色彩", "色温 6500K · 伽马 100%", KelvinColor(6500));
            }));
            resetLutBtn.InnerBorder.Padding = new Thickness(7, 2.5, 7, 2.5);

            _gpuKelvinSlider = new StudioSliderCard(VectorIcons.Sun, "无级色温 (3600K 暖黄 ↔ 9300K 冷白)", 3600, 9300, "K", resetLutBtn, UiPalette.Brush("#F59E0B"));
            _gpuKelvinSlider.ValueCommitted += v =>
            {
                _controller.SetGpuColorLut(v, null, false);
                ShowBanner("显卡色温 " + v + "K", v < 5600 ? "偏暖 · 适合夜间阅读" : (v > 7400 ? "偏冷 · 通透清爽" : "接近标准白点"), KelvinColor(v));
            };
            page2.Children.Add(_gpuKelvinSlider);

            _gpuGammaSlider = new StudioSliderCard(VectorIcons.Contrast, "伽马明暗通透度 (72% 暗部提亮 ↔ 145% 高反差)", 72, 145, "%");
            _gpuGammaSlider.ValueCommitted += v =>
            {
                _controller.SetGpuColorLut(null, v, false);
                int g = (int)Math.Round(Math.Max(0.0, Math.Min(1.0, (v - 72) / 73.0)) * 200 + 40);
                ShowBanner("伽马通透度 " + v + "%", v < 97 ? "暗部提亮" : (v > 103 ? "高反差" : "标准明暗"), Color.FromRgb((byte)g, (byte)g, (byte)g));
            };
            page2.Children.Add(_gpuGammaSlider);

            var ctCard = MakeThemedCard();
            var ctStack = new StackPanel();
            ctStack.Children.Add(MakeCardTitle(VectorIcons.Palette, "便携屏机身 DDC 硬件色温预设"));
            var ctGrid = new UniformGrid { Columns = 3, Margin = new Thickness(0, 7, 0, 0) };
            var ctDefs = new[]
            {
                Tuple.Create(1, "sRGB 色域"),
                Tuple.Create(4, "5000K 暖护眼"),
                Tuple.Create(5, "6500K 标准"),
                Tuple.Create(6, "7500K 清透"),
                Tuple.Create(8, "9300K 冷白"),
                Tuple.Create(11, "自定义 RGB")
            };
            foreach (var c in ctDefs)
            {
                int cp = c.Item1;
                string label = c.Item2;
                var cb = RegisterBtn(new StudioButton(label, () =>
                {
                    _controller.SetVcp(HardwareController.VCP_COLOR_PRESET, cp);
                    var snapNow = _controller.GetSnapshot(false).activeMonitor;
                    Color sw = cp == 1 ? Color.FromRgb(232, 240, 255)
                             : cp == 4 ? KelvinColor(5000)
                             : cp == 5 ? KelvinColor(6500)
                             : cp == 6 ? KelvinColor(7500)
                             : cp == 8 ? KelvinColor(9300)
                             : (snapNow != null ? RgbGainColor(snapNow.redGain, snapNow.greenGain, snapNow.blueGain) : Colors.White);
                    ShowBanner("色温模式 · " + label, "机身硬件色彩已切换", sw);
                }));
                cb.Margin = new Thickness(2);
                _colorButtons[cp] = cb;
                ctGrid.Children.Add(cb);
            }
            ctStack.Children.Add(ctGrid);
            ctCard.Child = ctStack;
            page2.Children.Add(ctCard);

            // Sharpness
            var shCard = MakeThemedCard();
            var shStack = new StackPanel();
            shStack.Children.Add(MakeCardTitle(VectorIcons.Contrast, "文字与图像边缘锐度 (0~4 档)"));
            var shGrid = new UniformGrid { Columns = 5, Margin = new Thickness(0, 7, 0, 0) };
            string[] shLabels = new[] { "0 柔和", "1", "2 标准", "3", "4 锐利" };
            for (int sv = 0; sv <= 4; sv++)
            {
                int val = sv;
                var sb = RegisterBtn(new StudioButton(shLabels[sv], () =>
                {
                    _controller.SetVcp(HardwareController.VCP_SHARPNESS, val);
                    ShowBanner("画面锐度 " + val + " / 4", val <= 1 ? "柔和细腻 · 适合影音" : (val >= 3 ? "边缘锐利 · 适合文字/设计" : "原生标准"), null);
                }));
                sb.Margin = new Thickness(2);
                _sharpButtons[val] = sb;
                shGrid.Children.Add(sb);
            }
            shStack.Children.Add(shGrid);
            shCard.Child = shStack;
            page2.Children.Add(shCard);

            // RGB Gains
            page2.Children.Add(MakeSectionLabel("RGB 三通道色彩增益校准 (拖动自动激活自定义 RGB)"));
            _rGainSlider = new StudioSliderCard(null, "R 红色通道增益", 0, 100, "", null, UiPalette.Brush("#EF4444"));
            _rGainSlider.ValueCommitted += v => { _controller.SetVcp(HardwareController.VCP_RED_GAIN, v); AnnounceRgb(); };
            page2.Children.Add(_rGainSlider);

            _gGainSlider = new StudioSliderCard(null, "G 绿色通道增益", 0, 100, "", null, UiPalette.Brush("#10B981"));
            _gGainSlider.ValueCommitted += v => { _controller.SetVcp(HardwareController.VCP_GREEN_GAIN, v); AnnounceRgb(); };
            page2.Children.Add(_gGainSlider);

            _bGainSlider = new StudioSliderCard(null, "B 蓝色通道增益", 0, 100, "", null, UiPalette.Brush("#3B82F6"));
            _bGainSlider.ValueCommitted += v => { _controller.SetVcp(HardwareController.VCP_BLUE_GAIN, v); AnnounceRgb(); };
            page2.Children.Add(_bGainSlider);

            var colorResetGrid = new UniformGrid { Columns = 2 };
            colorResetGrid.Children.Add(WrapMargin(RegisterBtn(new StudioButton("恢复默认亮度对比度", () =>
            {
                _controller.TriggerMonitorAction("reset_lum");
                ShowBanner("已恢复默认亮度与对比度", "已重新读取硬件寄存器", null);
            }, VectorIcons.Refresh))));
            colorResetGrid.Children.Add(WrapMargin(RegisterBtn(new StudioButton("恢复默认色彩与色温", () =>
            {
                _controller.TriggerMonitorAction("reset_color");
                ShowBanner("已恢复默认色彩与色温", "已重新读取硬件寄存器", KelvinColor(6500));
            }, VectorIcons.Refresh))));
            page2.Children.Add(colorResetGrid);

            _tabPages.Add(page2);
            mainStack.Children.Add(page2);

            // ================= TAB 3: DEVICE, AUDIO TARGET, HOTKEYS & WEB REMOTE =================
            var page3 = new StackPanel { Visibility = Visibility.Collapsed };

            // Audio output target selector
            var audCard = MakeThemedCard();
            var audStack = new StackPanel();
            audStack.Children.Add(MakeCardTitle(VectorIcons.Speaker, "受控 Windows 音频输出设备"));
            _audioCombo = new StudioDropdown
            {
                Margin = new Thickness(0, 7, 0, 0)
            };
            _audioCombo.SelectionChanged += (id, label) =>
            {
                _controller.SelectAudioDevice(id);
                ShowBanner("已切换受控音频通道: " + label);
            };
            audStack.Children.Add(_audioCombo);
            audCard.Child = audStack;
            page3.Children.Add(audCard);

            // Input Source & Anti-Mistouch Locks
            var devCard = MakeThemedCard();
            var devStack = new StackPanel();
            devStack.Children.Add(MakeCardTitle(VectorIcons.Bolt, "输入信号源与防误触控制"));
            var inGrid = new UniformGrid { Columns = 3, Margin = new Thickness(0, 9, 0, 8) };
            inGrid.Children.Add(WrapMargin(RegisterBtn(new StudioButton("Type-C 1", () => { _controller.SetVcp(HardwareController.VCP_INPUT_SOURCE, 15); ShowBanner("已发送切换信号源: Type-C 1"); }))));
            inGrid.Children.Add(WrapMargin(RegisterBtn(new StudioButton("Type-C 2", () => { _controller.SetVcp(HardwareController.VCP_INPUT_SOURCE, 16); ShowBanner("已发送切换信号源: Type-C 2"); }))));
            inGrid.Children.Add(WrapMargin(RegisterBtn(new StudioButton("Mini-HDMI", () => { _controller.SetVcp(HardwareController.VCP_INPUT_SOURCE, 17); ShowBanner("已发送切换信号源: Mini-HDMI"); }))));
            devStack.Children.Add(inGrid);

            var lockGrid = new UniformGrid { Columns = 2, Margin = new Thickness(0, 2, 0, 0) };
            _osdLockBtn = RegisterBtn(new StudioButton("机身实体键: 已解锁", () =>
            {
                var snap = _controller.GetSnapshot(false);
                bool locked = snap.activeMonitor != null && snap.activeMonitor.osdLock == 2;
                int next = locked ? 1 : 2;
                _controller.SetVcp(HardwareController.VCP_OSD_LOCK, next);
                ShowBanner(next == 2 ? "已锁定便携屏物理按键 (防误触)" : "已解锁便携屏物理按键");
            }, VectorIcons.Lock));
            lockGrid.Children.Add(WrapMargin(_osdLockBtn));

            _touchBtn = RegisterBtn(new StudioButton("屏幕触控: 已开启", () =>
            {
                var snap = _controller.GetSnapshot(false);
                if (!snap.touchSupported)
                {
                    ShowBanner("未检测到可控制的触控屏 HID 设备");
                    return;
                }
                bool next = !snap.touchEnabled;
                ShowBanner("正在切换屏幕触控 (若弹出授权请点击是)...");
                ThreadPool.QueueUserWorkItem(_ =>
                {
                    string msg;
                    _controller.SetTouchEnabled(next, out msg);
                    Dispatcher.BeginInvoke(new Action(() => ShowBanner(msg)));
                });
            }, VectorIcons.Touch));
            lockGrid.Children.Add(WrapMargin(_touchBtn));
            devStack.Children.Add(lockGrid);
            devCard.Child = devStack;
            page3.Children.Add(devCard);

            // Power Standby & Hardware Maintenance
            var maintCard = MakeThemedCard();
            var maintStack = new StackPanel();
            maintStack.Children.Add(MakeCardTitle(VectorIcons.Power, "电源待机与智能息屏"));
            var hwActGrid = new UniformGrid { Columns = 3, Margin = new Thickness(0, 9, 0, 8) };
            hwActGrid.Children.Add(WrapMargin(RegisterBtn(new StudioButton("一键息屏", () =>
            {
                ShowBanner("即将进入息屏待机 (移动鼠标或按键唤醒)...");
                _controller.TriggerMonitorAction("power_standby");
            }, VectorIcons.Power))));

            hwActGrid.Children.Add(WrapMargin(RegisterBtn(new StudioButton("同步硬件", () =>
            {
                _controller.RefreshAll();
                ShowBanner("已从便携屏硬件同步最新寄存器状态");
            }, VectorIcons.Refresh))));

            hwActGrid.Children.Add(WrapMargin(RegisterBtn(new StudioButton("恢复出厂", () =>
            {
                if (MessageBox.Show("确定要将 thinkplus TX16T 恢复出厂默认设置吗？", "确认恢复出厂", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    _controller.TriggerMonitorAction("reset_all");
                    ShowBanner("已发送恢复出厂设置指令");
                }
            }, VectorIcons.Refresh, danger: true))));

            maintStack.Children.Add(hwActGrid);

            _idleSleepCombo = new StudioDropdown
            {
                Margin = new Thickness(2, 0, 2, 7)
            };
            _idleSleepCombo.SetItems(new[]
            {
                new KeyValuePair<string, string>("0", "无操作自动息屏: 关闭"),
                new KeyValuePair<string, string>("1", "无操作自动息屏: 1 分钟"),
                new KeyValuePair<string, string>("3", "无操作自动息屏: 3 分钟"),
                new KeyValuePair<string, string>("5", "无操作自动息屏: 5 分钟"),
                new KeyValuePair<string, string>("10", "无操作自动息屏: 10 分钟"),
                new KeyValuePair<string, string>("15", "无操作自动息屏: 15 分钟"),
                new KeyValuePair<string, string>("30", "无操作自动息屏: 30 分钟")
            }, "0");
            _idleSleepCombo.SelectionChanged += (key, label) =>
            {
                int min;
                if (int.TryParse(key, out min))
                {
                    _controller.UpdateSettings(null, null, null, null, null, min, null, null);
                    ShowBanner(min > 0 ? ("已开启无操作 " + min + " 分钟自动息屏") : "已关闭无操作自动息屏");
                }
            };
            maintStack.Children.Add(_idleSleepCombo);

            var sleepOptGrid = new UniformGrid { Columns = 2 };
            _sleepOnLockBtn = RegisterBtn(new StudioButton("锁屏自动灭屏: 开启", () =>
            {
                var snap = _controller.GetSnapshot(false);
                bool next = !snap.sleepOnLock;
                _controller.UpdateSettings(null, null, null, null, null, null, next, null);
                ShowBanner(next ? "已开启锁屏后自动灭屏 (延迟 5 秒)" : "已关闭锁屏自动灭屏");
            }, VectorIcons.Moon));
            sleepOptGrid.Children.Add(WrapMargin(_sleepOnLockBtn));

            _skipFullscreenBtn = RegisterBtn(new StudioButton("全屏防打扰: 开启", () =>
            {
                var snap = _controller.GetSnapshot(false);
                bool next = !snap.idleSkipFullscreen;
                _controller.UpdateSettings(null, null, null, null, null, null, null, next);
                ShowBanner(next ? "全屏观影/演示时将跳过自动息屏" : "全屏时仍会按定时自动息屏");
            }));
            sleepOptGrid.Children.Add(WrapMargin(_skipFullscreenBtn));
            maintStack.Children.Add(sleepOptGrid);

            maintCard.Child = maintStack;
            page3.Children.Add(maintCard);

            // System AutoStart, Hotkeys & Web Remote
            var sysCard = MakeThemedCard();
            var sysStack = new StackPanel();
            sysStack.Children.Add(MakeCardTitle(VectorIcons.Globe, "系统驻留与网页/手机遥控"));
            var sysToggleGrid = new UniformGrid { Columns = 2, Margin = new Thickness(0, 9, 0, 8) };

            _hotkeyBtn = RegisterBtn(new StudioButton("全局快捷键: 开启", () =>
            {
                var snap = _controller.GetSnapshot(false);
                bool next = !snap.hotkeysEnabled;
                _controller.UpdateSettings(null, next, null);
                ShowBanner(next ? "已开启全局快捷键" : "已暂停全局快捷键");
            }));
            sysToggleGrid.Children.Add(WrapMargin(_hotkeyBtn));

            _autoStartBtn = RegisterBtn(new StudioButton("开机自启: 关闭", () =>
            {
                var snap = _controller.GetSnapshot(false);
                bool next = !snap.autoStart;
                _controller.UpdateSettings(next, null, null);
                ShowBanner(next ? "已开启随 Windows 自动启动" : "已关闭开机自动启动");
            }));
            sysToggleGrid.Children.Add(WrapMargin(_autoStartBtn));
            sysStack.Children.Add(sysToggleGrid);

            _localUrlLabel = new TextBlock { FontSize = 11.5, Margin = new Thickness(2, 2, 0, 4) };
            _lanUrlLabel = new TextBlock { FontSize = 11.5, Margin = new Thickness(2, 0, 0, 9) };
            sysStack.Children.Add(_localUrlLabel);
            sysStack.Children.Add(_lanUrlLabel);

            var urlBtnGrid = new UniformGrid { Columns = 2 };
            urlBtnGrid.Children.Add(WrapMargin(RegisterBtn(new StudioButton("浏览器打开本机网页端", () =>
            {
                if (_openWebCallback != null) _openWebCallback();
            }, VectorIcons.Globe, primary: true))));
            urlBtnGrid.Children.Add(WrapMargin(RegisterBtn(new StudioButton("复制手机局域网地址", () =>
            {
                if (!string.IsNullOrEmpty(_lanUrlValue))
                {
                    try
                    {
                        Clipboard.SetText(_lanUrlValue);
                        ShowBanner("已复制手机遥控地址: " + _lanUrlValue);
                    }
                    catch { }
                }
            }))));
            sysStack.Children.Add(urlBtnGrid);
            sysCard.Child = sysStack;
            page3.Children.Add(sysCard);

            _tabPages.Add(page3);

            // All pages share ONE grid cell: window height = tallest page, constant across tabs (inactive pages use Hidden, not Collapsed)
            var pagesContainer = new Grid();
            foreach (var tp in _tabPages)
            {
                mainStack.Children.Remove(tp);
                pagesContainer.Children.Add(tp);
            }

            _pageScroll = new ScrollViewer
            {
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
                MaxHeight = 560,
                Content = pagesContainer
            };

            var contentOverlayGrid = new Grid();
            contentOverlayGrid.Children.Add(_pageScroll);

            // High-visibility floating capsule Toast Pill anchored at TOP-CENTER of content area (never hidden by taskbar!)
            _toastText = new TextBlock
            {
                Text = "就绪",
                Foreground = Brushes.White,
                FontSize = 12.5,
                FontWeight = FontWeights.SemiBold,
                TextTrimming = TextTrimming.CharacterEllipsis
            };
            _toastDetail = new TextBlock
            {
                Foreground = UiPalette.Brush("#94A3B8"),
                FontSize = 11,
                Margin = new Thickness(0, 1, 0, 0),
                Visibility = Visibility.Collapsed,
                TextTrimming = TextTrimming.CharacterEllipsis
            };
            var toastCheckIcon = VectorIcons.Make(VectorIcons.Check, Brushes.White, 12, 2.6);
            var toastIconDisc = new Border
            {
                Width = 22,
                Height = 22,
                CornerRadius = new CornerRadius(11),
                Background = UiPalette.Brush("#10B981"),
                Margin = new Thickness(0, 0, 10, 0),
                VerticalAlignment = VerticalAlignment.Center,
                Child = new Grid { Children = { toastCheckIcon } }
            };
            toastCheckIcon.HorizontalAlignment = HorizontalAlignment.Center;
            _toastSwatch = new Ellipse
            {
                Width = 20,
                Height = 20,
                Stroke = Brushes.White,
                StrokeThickness = 2,
                Margin = new Thickness(0, 0, 10, 0),
                VerticalAlignment = VerticalAlignment.Center,
                Visibility = Visibility.Collapsed,
                Effect = new DropShadowEffect { Color = Colors.White, BlurRadius = 8, ShadowDepth = 0, Opacity = 0.35 }
            };
            var toastTextStack = new StackPanel { VerticalAlignment = VerticalAlignment.Center, MaxWidth = 290 };
            toastTextStack.Children.Add(_toastText);
            toastTextStack.Children.Add(_toastDetail);
            var toastRow = new StackPanel { Orientation = Orientation.Horizontal };
            toastRow.Children.Add(toastIconDisc);
            toastRow.Children.Add(_toastSwatch);
            toastRow.Children.Add(toastTextStack);

            _toastBanner = new Border
            {
                Background = UiPalette.Brush("#F2111827"),
                BorderBrush = UiPalette.Brush("#3B4C66"),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(14),
                Padding = new Thickness(12, 8, 16, 8),
                Margin = new Thickness(8, 6, 8, 0),
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Top,
                IsHitTestVisible = false,
                Visibility = Visibility.Collapsed,
                RenderTransform = _toastShift,
                Effect = new DropShadowEffect { Color = Colors.Black, BlurRadius = 18, ShadowDepth = 4, Opacity = 0.45 },
                Child = toastRow
            };
            Panel.SetZIndex(_toastBanner, 99);
            contentOverlayGrid.Children.Add(_toastBanner);

            mainStack.Children.Add(contentOverlayGrid);

            _toastTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(2400) };
            _toastTimer.Tick += (s, e) =>
            {
                _toastTimer.Stop();
                int gen = _toastGen;
                var fade = new DoubleAnimation(0, TimeSpan.FromMilliseconds(260));
                fade.Completed += (s2, e2) =>
                {
                    if (gen == _toastGen) _toastBanner.Visibility = Visibility.Collapsed;
                };
                _toastBanner.BeginAnimation(UIElement.OpacityProperty, fade);
            };

            _outerShell.Child = mainStack;
            Content = _outerShell;

            SizeChanged += (s, e) =>
            {
                if (IsVisible && e.HeightChanged)
                {
                    ClampToScreenWorkArea();
                }
            };

            Deactivated += (s, e) =>
            {
                _lastDeactivatedUtc = DateTime.UtcNow;
                _resCombo.CloseDropDown();
                _audioCombo.CloseDropDown();
                _idleSleepCombo.CloseDropDown();
                if (!_isPinned) Hide();
            };

            IsVisibleChanged += (s, e) =>
            {
                if (!IsVisible) MemoryHelper.TrimWorkingSet();
            };

            SwitchTab(0);
            ApplyThemePalette();
        }

        private StudioButton RegisterBtn(StudioButton b)
        {
            _allStaticButtons.Add(b);
            return b;
        }

        private static FrameworkElement WrapMargin(FrameworkElement el)
        {
            el.Margin = new Thickness(2);
            return el;
        }

        private Border MakeThemedCard()
        {
            var c = new Border
            {
                CornerRadius = new CornerRadius(10),
                BorderThickness = new Thickness(1),
                Padding = new Thickness(12, 10, 12, 10),
                Margin = new Thickness(0, 0, 0, 8)
            };
            _themedCards.Add(c);
            return c;
        }

        private StackPanel MakeCardTitle(string iconPath, string title)
        {
            var sp = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            var ic = VectorIcons.Make(iconPath, _palette.Accent, 13.5, 1.9);
            ic.Margin = new Thickness(0, 0, 6, 0);
            sp.Children.Add(ic);
            var tb = new TextBlock
            {
                Text = title,
                FontSize = 12.5,
                FontWeight = FontWeights.SemiBold,
                VerticalAlignment = VerticalAlignment.Center
            };
            _sectionHeaders.Add(tb);
            sp.Children.Add(tb);
            return sp;
        }

        private TextBlock MakeSectionLabel(string text)
        {
            var tb = new TextBlock
            {
                Text = text,
                FontSize = 11.5,
                FontWeight = FontWeights.SemiBold,
                Margin = new Thickness(3, 0, 0, 6)
            };
            _sectionHeaders.Add(tb);
            return tb;
        }

        private void OnHeaderDragMouseDown(object sender, MouseButtonEventArgs e)
        {
            // CRITICAL FIX: Never call DragMove() if the click originated inside any Button, ComboBox, or interactive control!
            DependencyObject node = e.OriginalSource as DependencyObject;
            while (node != null && node != this)
            {
                if (node is ButtonBase || node is ComboBox || node is ComboBoxItem || node is StudioDropdown)
                {
                    return;
                }
                node = VisualTreeHelper.GetParent(node);
            }

            if (e.ChangedButton == MouseButton.Left && e.ButtonState == MouseButtonState.Pressed)
            {
                try { DragMove(); } catch { }
            }
        }

        private void SwitchTab(int index)
        {
            _activeTabIndex = index;
            for (int i = 0; i < _tabPages.Count; i++)
            {
                _tabPages[i].Visibility = (i == index) ? Visibility.Visible : Visibility.Hidden;
                _tabButtons[i].SetSelected(i == index);
            }
        }

        private void TogglePinned()
        {
            _isPinned = !_isPinned;
            _pinBtn.SetText(_isPinned ? "已置顶" : "置顶");
            _pinBtn.SetSelected(_isPinned);
            _controller.UpdateSettings(null, null, null, null, _isPinned);
            ShowBanner(_isPinned ? "已固定窗口在桌面 (可拖动顶部标题栏移动)" : "已取消固定 (点击窗口外部自动收起至托盘)");
        }

        private void ToggleTheme()
        {
            _darkTheme = !_darkTheme;
            _palette = _darkTheme ? UiPalette.Dark : UiPalette.Light;
            ApplyThemePalette();
            _controller.UpdateSettings(null, null, null, _darkTheme, null);
            ShowBanner(_darkTheme ? "已切换至深色工作室主题" : "已切换至清爽亮色主题");
        }

        private void ApplyThemePalette()
        {
            var p = _palette;
            _outerShell.Background = p.WindowBg;
            _outerShell.BorderBrush = p.WindowBorder;

            _heroCard.Background = p.CardBg;
            _heroCard.BorderBrush = p.CardBorder;
            _modelTitle.Foreground = p.TextPrimary;
            _statusSub.Foreground = p.TextSecondary;
            _onlineBadge.Background = p.EmeraldSoft;
            _onlineBadgeText.Foreground = p.Emerald;

            _tabBarCard.Background = p.SubtleBg;

            foreach (var c in _themedCards)
            {
                c.Background = p.CardBg;
                c.BorderBrush = p.CardBorder;
            }

            foreach (var h in _sectionHeaders)
            {
                h.Foreground = p.TextPrimary;
            }

            _localUrlLabel.Foreground = p.TextSecondary;
            _lanUrlLabel.Foreground = p.TextSecondary;

            // Toast keeps its own dark glass style in both themes

            _briSlider.ApplyPalette(p);
            _conSlider.ApplyPalette(p);
            _hwVolSlider.ApplyPalette(p);
            _sysVolSlider.ApplyPalette(p);
            _dimmerSlider.ApplyPalette(p);
            _warmSlider.ApplyPalette(p);
            _gpuKelvinSlider.ApplyPalette(p);
            _gpuGammaSlider.ApplyPalette(p);
            _rGainSlider.ApplyPalette(p);
            _gGainSlider.ApplyPalette(p);
            _bGainSlider.ApplyPalette(p);
            _resCombo.ApplyPalette(p);
            _audioCombo.ApplyPalette(p);
            _idleSleepCombo.ApplyPalette(p);

            foreach (var btn in _allStaticButtons)
            {
                btn.ApplyPalette(p);
            }
            foreach (var btn in _presetButtons.Values)
            {
                btn.ApplyPalette(p);
            }
            foreach (UIElement child in _hzPanel.Children)
            {
                var b = child as StudioButton;
                if (b != null) b.ApplyPalette(p);
            }
            foreach (UIElement child in _dpiPanel.Children)
            {
                var b = child as StudioButton;
                if (b != null) b.ApplyPalette(p);
            }
        }

        public void ShowBanner(string message, string detail = null, Color? swatch = null)
        {
            if (string.IsNullOrEmpty(message)) return;
            _toastText.Text = message;
            if (string.IsNullOrEmpty(detail))
            {
                _toastDetail.Visibility = Visibility.Collapsed;
            }
            else
            {
                _toastDetail.Text = detail;
                _toastDetail.Visibility = Visibility.Visible;
            }
            if (swatch.HasValue)
            {
                _toastSwatch.Fill = new SolidColorBrush(swatch.Value);
                _toastSwatch.Visibility = Visibility.Visible;
            }
            else
            {
                _toastSwatch.Visibility = Visibility.Collapsed;
            }

            _toastGen++;
            bool wasHidden = _toastBanner.Visibility != Visibility.Visible || _toastBanner.Opacity < 0.5;
            _toastBanner.BeginAnimation(UIElement.OpacityProperty, null);
            _toastBanner.Visibility = Visibility.Visible;
            if (wasHidden)
            {
                _toastBanner.Opacity = 0;
                _toastBanner.BeginAnimation(UIElement.OpacityProperty, new DoubleAnimation(1, TimeSpan.FromMilliseconds(170)));
                _toastShift.BeginAnimation(TranslateTransform.YProperty, new DoubleAnimation(-10, 0, TimeSpan.FromMilliseconds(240)) { EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut } });
            }
            else
            {
                _toastBanner.Opacity = 1;
            }
            _toastTimer.Stop();
            _toastTimer.Start();
        }

        private void AnnounceRgb()
        {
            var m = _controller.GetSnapshot(false).activeMonitor;
            if (m == null) return;
            ShowBanner("自定义 RGB 增益", string.Format("R {0}  ·  G {1}  ·  B {2}", m.redGain, m.greenGain, m.blueGain), RgbGainColor(m.redGain, m.greenGain, m.blueGain));
        }

        private static Color RgbGainColor(int r, int g, int b)
        {
            Func<int, byte> f = v => (byte)Math.Max(60, Math.Min(255, 110 + v * 1.45));
            return Color.FromRgb(f(r), f(g), f(b));
        }

        private static Color KelvinColor(int kelvin)
        {
            double t = kelvin / 100.0, r, g, b;
            if (t <= 66) { r = 255; g = 99.4708025861 * Math.Log(t) - 161.1195681661; b = t <= 19 ? 0 : 138.5177312231 * Math.Log(t - 10) - 305.0447927307; }
            else { r = 329.698727446 * Math.Pow(t - 60, -0.1332047592); g = 288.1221695283 * Math.Pow(t - 60, -0.0755148492); b = 255; }
            Func<double, byte> c = v => (byte)Math.Max(0, Math.Min(255, v));
            return Color.FromRgb(c(r), c(g), c(b));
        }

        private void OnResolutionSelected(string key, string label)
        {
            if (string.IsNullOrEmpty(key)) return;
            var parts = key.Split('x');
            if (parts.Length == 2)
            {
                int w, h;
                if (int.TryParse(parts[0], out w) && int.TryParse(parts[1], out h))
                {
                    string msg;
                    _controller.ApplyDisplayMode(w, h, null, null, out msg);
                    ShowBanner(msg);
                }
            }
        }

        public void RenderState(SystemStateSnapshot state)
        {
            if (state == null) return;

            if (state.darkTheme != _darkTheme)
            {
                _darkTheme = state.darkTheme;
                _palette = _darkTheme ? UiPalette.Dark : UiPalette.Light;
                ApplyThemePalette();
            }

            if (state.windowPinned != _isPinned)
            {
                _isPinned = state.windowPinned;
                _pinBtn.SetText(_isPinned ? "已置顶" : "置顶");
                _pinBtn.SetSelected(_isPinned);
            }

            var mon = state.activeMonitor;
            if (mon != null)
            {
                _modelTitle.Text = mon.modelName;
                _onlineBadgeText.Text = mon.ddcSupported ? "DDC 在线" : "仅系统级";
                _statusSub.Text = string.Format("{0}×{1} @{2}Hz · 缩放 {3}% · {4}",
                    mon.width, mon.height, mon.refreshRate, mon.dpiScale,
                    mon.orientation == 0 ? "横屏" : "竖屏/旋转");

                _briSlider.SetValue(mon.brightness, mon.brightnessMax);
                _conSlider.SetValue(mon.contrast, mon.contrastMax);
                _hwVolSlider.SetValue(mon.speakerVolume, mon.speakerVolumeMax);

                _rGainSlider.SetValue(mon.redGain, 100);
                _gGainSlider.SetValue(mon.greenGain, 100);
                _bGainSlider.SetValue(mon.blueGain, 100);

                foreach (var kv in _colorButtons) kv.Value.SetSelected(mon.colorPreset == kv.Key);
                foreach (var kv in _sharpButtons) kv.Value.SetSelected(mon.sharpness == kv.Key);
                foreach (var kv in _orientButtons) kv.Value.SetSelected(mon.orientation == kv.Key);

                bool locked = mon.osdLock == 2;
                _osdLockBtn.SetText(locked ? "机身实体键: 已锁定" : "机身实体键: 已解锁");
                _osdLockBtn.SetSelected(locked);

                if (!state.touchSupported)
                {
                    _touchBtn.SetText("屏幕触控: 未检测");
                    _touchBtn.SetSelected(false);
                }
                else if (state.touchEnabled)
                {
                    _touchBtn.SetText("屏幕触控: 已开启");
                    _touchBtn.SetSelected(false);
                }
                else
                {
                    _touchBtn.SetText("屏幕触控: 已关闭");
                    _touchBtn.SetSelected(true);
                }

                // Refresh Rate buttons (only rebuild if list changes!)
                if (mon.availableRefreshRates != null)
                {
                    string hzSig = string.Join(",", mon.availableRefreshRates);
                    if (hzSig != _renderedHzSignature)
                    {
                        _renderedHzSignature = hzSig;
                        _hzPanel.Children.Clear();
                        foreach (int hz in mon.availableRefreshRates)
                        {
                            int targetHz = hz;
                            var hb = new StudioButton(targetHz + " Hz", () =>
                            {
                                string msg;
                                _controller.ApplyDisplayMode(null, null, targetHz, null, out msg);
                                ShowBanner(msg);
                            });
                            hb.Tag = targetHz;
                            hb.Margin = new Thickness(0, 0, 6, 6);
                            hb.ApplyPalette(_palette);
                            _hzPanel.Children.Add(hb);
                        }
                    }
                    foreach (UIElement el in _hzPanel.Children)
                    {
                        var hb = el as StudioButton;
                        if (hb != null && hb.Tag is int)
                        {
                            hb.SetSelected((int)hb.Tag == mon.refreshRate);
                        }
                    }
                }

                // Resolution Dropdown
                if (mon.availableResolutions != null)
                {
                    string resSig = string.Join("|", mon.availableResolutions.Select(r => r.width + "x" + r.height));
                    string curKey = mon.width + "x" + mon.height;
                    if (resSig != _renderedResSignature)
                    {
                        _renderedResSignature = resSig;
                        _resCombo.SetItems(
                            mon.availableResolutions.Select(r => new KeyValuePair<string, string>(r.width + "x" + r.height, r.label)),
                            curKey);
                    }
                    else
                    {
                        _resCombo.SetSelectedKey(curKey);
                    }
                }

                // DPI Scale buttons
                if (mon.availableDpiScales != null)
                {
                    string dpiSig = string.Join(",", mon.availableDpiScales);
                    if (dpiSig != _renderedDpiSignature)
                    {
                        _renderedDpiSignature = dpiSig;
                        _dpiPanel.Children.Clear();
                        foreach (int sc in mon.availableDpiScales)
                        {
                            int targetSc = sc;
                            var db = new StudioButton(targetSc + "%", () =>
                            {
                                string msg;
                                _controller.SetDpiScale(targetSc, out msg);
                                ShowBanner(msg);
                            });
                            db.Tag = targetSc;
                            db.Margin = new Thickness(0, 0, 6, 6);
                            db.ApplyPalette(_palette);
                            _dpiPanel.Children.Add(db);
                        }
                    }
                    foreach (UIElement el in _dpiPanel.Children)
                    {
                        var db = el as StudioButton;
                        if (db != null && db.Tag is int)
                        {
                            db.SetSelected((int)db.Tag == mon.dpiScale);
                        }
                    }
                }
            }

            // Software Eye-Care & GPU LUT Sliders
            _dimmerSlider.SetValue(state.softwareDimmer, 75);
            _warmSlider.SetValue(state.warmFilter, 60);
            _gpuKelvinSlider.SetValue(state.gpuColorTempK > 0 ? state.gpuColorTempK : 6500, 9300);
            _gpuGammaSlider.SetValue(state.gpuGamma > 0 ? state.gpuGamma : 100, 145);

            // Audio
            var audio = state.activeAudio ?? state.tx16tAudio ?? state.defaultAudio;
            if (audio != null)
            {
                _sysVolSlider.SetTitle(audio.isTX16T ? "系统输出音量 (Lenovo TX16T)" : ("系统音量 (" + audio.name + ")"));
                _sysVolSlider.SetValue(audio.volume, 100);
                _muteBtn.SetText(audio.muted ? "已静音" : "静音");
                _muteBtn.SetSelected(audio.muted);
            }

            if (state.audioEndpoints != null)
            {
                string audSig = string.Join("|", state.audioEndpoints.Select(a => a.id));
                string curAudioId = audio != null ? audio.id : "";
                if (audSig != _renderedAudioSignature)
                {
                    _renderedAudioSignature = audSig;
                    _audioCombo.SetItems(
                        state.audioEndpoints.Select(a => new KeyValuePair<string, string>(a.id, a.name + (a.isDefault ? " (系统默认)" : ""))),
                        curAudioId);
                }
                else if (audio != null)
                {
                    _audioCombo.SetSelectedKey(curAudioId);
                }
            }

            // Presets (update selection in-place without destroying buttons mid-click!)
            if (state.presets != null)
            {
                string pSig = string.Join("|", state.presets.Select(p => p.id + ":" + p.name));
                if (pSig != _renderedPresetsSignature)
                {
                    _renderedPresetsSignature = pSig;
                    _presetGrid.Children.Clear();
                    _presetButtons.Clear();
                    foreach (var p in state.presets.Take(6))
                    {
                        string pid = p.id;
                        string pname = p.name;
                        var pb = new StudioButton(pname + "  (" + p.brightness + "%)", () =>
                        {
                            _controller.ApplyPreset(pid);
                            ShowBanner("已切换情景模式: " + pname);
                        });
                        pb.Margin = new Thickness(2);
                        pb.ApplyPalette(_palette);
                        _presetButtons[pid] = pb;
                        _presetGrid.Children.Add(pb);
                    }
                }
                foreach (var kv in _presetButtons)
                {
                    kv.Value.SetSelected(state.activePresetId == kv.Key);
                }
            }

            // System toggles
            _hotkeyBtn.SetText(state.hotkeysEnabled ? "全局快捷键: 已开启" : "全局快捷键: 已关闭");
            _hotkeyBtn.SetSelected(state.hotkeysEnabled);

            _autoStartBtn.SetText(state.autoStart ? "开机自启: 已开启" : "开机自启: 已关闭");
            _autoStartBtn.SetSelected(state.autoStart);

            _idleSleepCombo.SetSelectedKey(state.idleSleepMinutes.ToString());
            _sleepOnLockBtn.SetText(state.sleepOnLock ? "锁屏自动灭屏: 开启" : "锁屏自动灭屏: 关闭");
            _sleepOnLockBtn.SetSelected(state.sleepOnLock);
            _skipFullscreenBtn.SetText(state.idleSkipFullscreen ? "全屏防打扰: 开启" : "全屏防打扰: 关闭");
            _skipFullscreenBtn.SetSelected(state.idleSkipFullscreen);

            string localUrl = !string.IsNullOrEmpty(state.localWebUrl) ? state.localWebUrl : ("http://127.0.0.1:" + state.webPort);
            string lanUrl = (state.webUrls != null)
                ? (state.webUrls.FirstOrDefault(u => !u.Contains("127.0.0.1") && !u.Contains("localhost")) ?? localUrl)
                : localUrl;
            _lanUrlValue = lanUrl;
            _localUrlLabel.Text = "本机网页直连 (免代理): " + localUrl;
            _lanUrlLabel.Text = "同 Wi-Fi 手机遥控地址: " + lanUrl;
        }

        public void ShowNearTrayOrCenter(bool initialLaunch = false)
        {
            RenderState(_controller.GetSnapshot(true));
            if (!IsVisible) Show();
            UpdateLayout();

            var cursorPx = Forms.Control.MousePosition;
            var screen = Forms.Screen.FromPoint(cursorPx);
            var workArea = screen.WorkingArea;

            var source = PresentationSource.FromVisual(this);
            double dpiX = 1.0, dpiY = 1.0;
            if (source != null && source.CompositionTarget != null)
            {
                dpiX = source.CompositionTarget.TransformFromDevice.M11;
                dpiY = source.CompositionTarget.TransformFromDevice.M22;
            }

            double waLeft = workArea.Left * dpiX;
            double waTop = workArea.Top * dpiY;
            double waRight = workArea.Right * dpiX;
            double waBottom = workArea.Bottom * dpiY;
            double waHeight = waBottom - waTop;

            // Dynamically cap ScrollViewer height so window never exceeds screen working area
            _pageScroll.MaxHeight = Math.Max(340, waHeight - 190);
            UpdateLayout();

            if (initialLaunch)
            {
                Left = Math.Max(waLeft + 10, waRight - ActualWidth - 14);
                Top = Math.Max(waTop + 10, waBottom - ActualHeight - 14);
            }
            else
            {
                double curX = cursorPx.X * dpiX;
                double targetLeft = curX - (ActualWidth / 2.0);
                if (targetLeft + ActualWidth > waRight - 10) targetLeft = waRight - ActualWidth - 10;
                if (targetLeft < waLeft + 10) targetLeft = waLeft + 10;

                double targetTop = waBottom - ActualHeight - 10;
                if (targetTop < waTop + 10) targetTop = waTop + 10;

                Left = targetLeft;
                Top = targetTop;
            }

            ClampToScreenWorkArea();
            Activate();
        }

        private void ClampToScreenWorkArea()
        {
            try
            {
                var source = PresentationSource.FromVisual(this);
                double dpiX = 1.0, dpiY = 1.0;
                if (source != null && source.CompositionTarget != null)
                {
                    dpiX = source.CompositionTarget.TransformFromDevice.M11;
                    dpiY = source.CompositionTarget.TransformFromDevice.M22;
                }

                var centerPx = new Drawing.Point(
                    (int)((Left + ActualWidth / 2.0) / dpiX),
                    (int)((Top + ActualHeight / 2.0) / dpiY)
                );
                var screen = Forms.Screen.FromPoint(centerPx);
                var workArea = screen.WorkingArea;

                double waTop = workArea.Top * dpiY;
                double waBottom = workArea.Bottom * dpiY;
                double waLeft = workArea.Left * dpiX;
                double waRight = workArea.Right * dpiX;

                _pageScroll.MaxHeight = Math.Max(320, (waBottom - waTop) - 190);

                if (Top + ActualHeight > waBottom - 6)
                {
                    Top = Math.Max(waTop + 6, waBottom - ActualHeight - 8);
                }
                if (Top < waTop + 6) Top = waTop + 6;
                if (Left + ActualWidth > waRight - 6) Left = Math.Max(waLeft + 6, waRight - ActualWidth - 8);
                if (Left < waLeft + 6) Left = waLeft + 6;
            }
            catch
            {
            }
        }
    }

    internal static class MemoryHelper
    {
        [DllImport("kernel32.dll")]
        private static extern IntPtr GetCurrentProcess();

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool SetProcessWorkingSetSize(IntPtr hProcess, IntPtr dwMinimumWorkingSetSize, IntPtr dwMaximumWorkingSetSize);

        public static void TrimWorkingSet()
        {
            try
            {
                SetProcessWorkingSetSize(GetCurrentProcess(), new IntPtr(-1), new IntPtr(-1));
            }
            catch
            {
            }
        }
    }

    public class TrayAppCoordinator : IDisposable
    {
        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool DestroyIcon(IntPtr hIcon);

        private const uint MOD_ALT = 0x0001;
        private const uint MOD_CONTROL = 0x0002;
        private const uint MOD_SHIFT = 0x0004;
        private const uint MOD_NOREPEAT = 0x4000;

        private const int WM_HOTKEY = 0x0312;
        private const int WM_DISPLAYCHANGE = 0x007E;

        private const int HK_BRI_UP = 101;
        private const int HK_BRI_DOWN = 102;
        private const int HK_HWVOL_UP = 103;
        private const int HK_HWVOL_DOWN = 104;
        private const int HK_SYSVOL_UP = 105;
        private const int HK_SYSVOL_DOWN = 106;
        private const int HK_MUTE = 107;
        private const int HK_PRESET_1 = 108;
        private const int HK_PRESET_2 = 109;
        private const int HK_PRESET_3 = 110;
        private const int HK_PRESET_4 = 111;

        private readonly HardwareController _controller;
        private readonly Dispatcher _dispatcher;
        private readonly Forms.NotifyIcon _notifyIcon;
        private readonly Drawing.Icon _customIcon;
        private readonly StudioControlWindow _window;
        private readonly HudOverlayWindow _hud;
        private ScreenFilterOverlayWindow _filterOverlay;
        private HwndSource _messageSink;
        private bool _hotkeysRegistered;
        private int _webPort;

        public TrayAppCoordinator(HardwareController controller, int webPort)
        {
            _controller = controller;
            _webPort = webPort;
            _dispatcher = Dispatcher.CurrentDispatcher;

            _window = new StudioControlWindow(_controller, OpenWebConsole);
            _hud = new HudOverlayWindow();
            _filterOverlay = null;

            _customIcon = CreateThinkTrayIcon();
            _notifyIcon = new Forms.NotifyIcon
            {
                Icon = _customIcon,
                Text = "thinkplus TX16T 控制中心 (单击打开面板 / 右键菜单)",
                Visible = true,
                ContextMenuStrip = BuildContextMenu()
            };

            _notifyIcon.MouseClick += (s, e) =>
            {
                if (e.Button == Forms.MouseButtons.Left)
                {
                    _dispatcher.BeginInvoke(new Action(() =>
                    {
                        if (_window.IsVisible)
                        {
                            _window.Hide();
                        }
                        else if ((DateTime.UtcNow - _window.LastDeactivatedUtc).TotalMilliseconds > 220)
                        {
                            _window.ShowNearTrayOrCenter(false);
                        }
                    }));
                }
            };

            InitWin32MessageSink();
            SyncHotkeysRegistration();

            _controller.StateChanged += snap =>
            {
                _dispatcher.BeginInvoke(new Action(() =>
                {
                    SyncHotkeysRegistration();
                    if (snap.softwareDimmer > 0 || snap.warmFilter > 0)
                    {
                        if (_filterOverlay == null) _filterOverlay = new ScreenFilterOverlayWindow();
                        _filterOverlay.ApplyOverlay(snap.softwareDimmer, snap.warmFilter, _controller.GetActiveMonitorBounds());
                    }
                    else if (_filterOverlay != null)
                    {
                        _filterOverlay.Close();
                        _filterOverlay = null;
                        MemoryHelper.TrimWorkingSet();
                    }
                    if (_window.IsVisible)
                    {
                        _window.RenderState(snap);
                    }
                }));
            };
        }

        public void ShowInitial()
        {
            _dispatcher.BeginInvoke(new Action(() =>
            {
                _window.ShowNearTrayOrCenter(true);
            }), DispatcherPriority.Loaded);
        }

        public void OpenWebConsole()
        {
            // Use 127.0.0.1 explicitly so Chrome/Edge always bypasses v2rayN / SwitchyOmega proxies!
            string url = "http://127.0.0.1:" + _webPort + "/";
            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = url,
                    UseShellExecute = true
                });
            }
            catch
            {
                try
                {
                    Process.Start("explorer.exe", url);
                }
                catch { }
            }
        }

        private Forms.ContextMenuStrip BuildContextMenu()
        {
            var menu = new Forms.ContextMenuStrip();

            var itemOpen = new Forms.ToolStripMenuItem("显示 TX16T 控制中心");
            itemOpen.Font = new Drawing.Font(itemOpen.Font, Drawing.FontStyle.Bold);
            itemOpen.Click += (s, e) => _dispatcher.BeginInvoke(new Action(() => _window.ShowNearTrayOrCenter(false)));
            menu.Items.Add(itemOpen);

            var itemWeb = new Forms.ToolStripMenuItem("打开 Web 网页控制台 (127.0.0.1)");
            itemWeb.Click += (s, e) => OpenWebConsole();
            menu.Items.Add(itemWeb);

            menu.Items.Add(new Forms.ToolStripSeparator());

            var subHz = new Forms.ToolStripMenuItem("快速切换刷新率");
            menu.Items.Add(subHz);

            var subPresets = new Forms.ToolStripMenuItem("一键情景模式");
            menu.Items.Add(subPresets);

            var itemStandby = new Forms.ToolStripMenuItem("一键息屏待机");
            itemStandby.Click += (s, e) => _controller.TriggerMonitorAction("power_standby");
            menu.Items.Add(itemStandby);

            menu.Items.Add(new Forms.ToolStripSeparator());

            var itemHotkeys = new Forms.ToolStripMenuItem("启用全局快捷键");
            itemHotkeys.Click += (s, e) =>
            {
                var snap = _controller.GetSnapshot(false);
                _controller.UpdateSettings(null, !snap.hotkeysEnabled, null);
            };
            menu.Items.Add(itemHotkeys);

            var itemAutoStart = new Forms.ToolStripMenuItem("开机自动启动");
            itemAutoStart.Click += (s, e) =>
            {
                var snap = _controller.GetSnapshot(false);
                _controller.UpdateSettings(!snap.autoStart, null, null);
            };
            menu.Items.Add(itemAutoStart);

            menu.Items.Add(new Forms.ToolStripSeparator());

            var itemExit = new Forms.ToolStripMenuItem("退出程序");
            itemExit.Click += (s, e) =>
            {
                _notifyIcon.Visible = false;
                Application.Current.Shutdown();
            };
            menu.Items.Add(itemExit);

            menu.Opening += (s, e) =>
            {
                var snap = _controller.GetSnapshot(false);
                itemHotkeys.Checked = snap.hotkeysEnabled;
                itemAutoStart.Checked = snap.autoStart;

                subHz.DropDownItems.Clear();
                if (snap.activeMonitor != null && snap.activeMonitor.availableRefreshRates != null)
                {
                    foreach (int hz in snap.activeMonitor.availableRefreshRates)
                    {
                        int targetHz = hz;
                        var hi = new Forms.ToolStripMenuItem(targetHz + " Hz")
                        {
                            Checked = (snap.activeMonitor.refreshRate == targetHz)
                        };
                        hi.Click += (sender, args) =>
                        {
                            string msg;
                            _controller.ApplyDisplayMode(null, null, targetHz, null, out msg);
                        };
                        subHz.DropDownItems.Add(hi);
                    }
                }

                subPresets.DropDownItems.Clear();
                if (snap.presets != null)
                {
                    foreach (var p in snap.presets)
                    {
                        string pid = p.id;
                        var pi = new Forms.ToolStripMenuItem(p.name)
                        {
                            Checked = (snap.activePresetId == pid)
                        };
                        pi.Click += (sender, args) => _controller.ApplyPreset(pid);
                        subPresets.DropDownItems.Add(pi);
                    }
                }
            };

            return menu;
        }

        private void InitWin32MessageSink()
        {
            var parameters = new HwndSourceParameters("ThinkTX16THotkeySink")
            {
                Width = 0,
                Height = 0,
                WindowStyle = 0
            };
            _messageSink = new HwndSource(parameters);
            _messageSink.AddHook(WndProc);
        }

        public void SyncHotkeysRegistration()
        {
            if (_messageSink == null) return;
            bool shouldEnable = _controller.GetSnapshot(false).hotkeysEnabled;
            IntPtr hwnd = _messageSink.Handle;

            if (shouldEnable && !_hotkeysRegistered)
            {
                uint ctrlAlt = MOD_CONTROL | MOD_ALT | MOD_NOREPEAT;
                uint ctrlAltShift = MOD_CONTROL | MOD_ALT | MOD_SHIFT | MOD_NOREPEAT;

                RegisterHotKey(hwnd, HK_BRI_UP, ctrlAlt, 0x26);
                RegisterHotKey(hwnd, HK_BRI_DOWN, ctrlAlt, 0x28);
                RegisterHotKey(hwnd, HK_HWVOL_UP, ctrlAlt, 0x27);
                RegisterHotKey(hwnd, HK_HWVOL_DOWN, ctrlAlt, 0x25);
                RegisterHotKey(hwnd, HK_SYSVOL_UP, ctrlAltShift, 0x26);
                RegisterHotKey(hwnd, HK_SYSVOL_DOWN, ctrlAltShift, 0x28);
                RegisterHotKey(hwnd, HK_MUTE, ctrlAlt, 0x4D);
                RegisterHotKey(hwnd, HK_PRESET_1, ctrlAlt, 0x31);
                RegisterHotKey(hwnd, HK_PRESET_2, ctrlAlt, 0x32);
                RegisterHotKey(hwnd, HK_PRESET_3, ctrlAlt, 0x33);
                RegisterHotKey(hwnd, HK_PRESET_4, ctrlAlt, 0x34);
                _hotkeysRegistered = true;
            }
            else if (!shouldEnable && _hotkeysRegistered)
            {
                UnregisterAllHotkeys();
            }
        }

        private void UnregisterAllHotkeys()
        {
            if (_messageSink == null) return;
            IntPtr hwnd = _messageSink.Handle;
            for (int id = HK_BRI_UP; id <= HK_PRESET_4; id++)
            {
                UnregisterHotKey(hwnd, id);
            }
            _hotkeysRegistered = false;
        }

        private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
        {
            if (msg == WM_DISPLAYCHANGE)
            {
                _controller.RefreshAll(750);
            }
            else if (msg == WM_HOTKEY)
            {
                HandleHotkey(wParam.ToInt32());
                handled = true;
            }
            return IntPtr.Zero;
        }

        private void HandleHotkey(int id)
        {
            var bounds = _controller.GetActiveMonitorBounds();
            switch (id)
            {
                case HK_BRI_UP:
                case HK_BRI_DOWN:
                    {
                        int v = _controller.AdjustVcpDelta(HardwareController.VCP_BRIGHTNESS, id == HK_BRI_UP ? 5 : -5);
                        _hud.ShowToast("便携屏硬件亮度", v + "%", v / 100.0, bounds);
                        break;
                    }
                case HK_HWVOL_UP:
                case HK_HWVOL_DOWN:
                    {
                        int v = _controller.AdjustVcpDelta(HardwareController.VCP_SPEAKER_VOLUME, id == HK_HWVOL_UP ? 5 : -5);
                        _hud.ShowToast("便携屏功放音量", v + "%", v / 100.0, bounds);
                        break;
                    }
                case HK_SYSVOL_UP:
                case HK_SYSVOL_DOWN:
                    {
                        var ep = _controller.SetAudioVolume("active", null, null, id == HK_SYSVOL_UP ? 5 : -5);
                        int v = ep != null ? ep.volume : 0;
                        _hud.ShowToast("系统输出音量", v + "%", v / 100.0, bounds);
                        break;
                    }
                case HK_MUTE:
                    {
                        var ep = _controller.ToggleMute("active");
                        bool m = ep != null && ep.muted;
                        int v = ep != null ? ep.volume : 0;
                        _hud.ShowToast(m ? "音频输出已静音" : "音频输出已恢复", m ? "MUTE" : (v + "%"), m ? 0.0 : (v / 100.0), bounds);
                        break;
                    }
                case HK_PRESET_1:
                case HK_PRESET_2:
                case HK_PRESET_3:
                case HK_PRESET_4:
                    {
                        int idx = id - HK_PRESET_1;
                        var snap = _controller.GetSnapshot(false);
                        if (snap.presets != null && idx >= 0 && idx < snap.presets.Count)
                        {
                            var p = snap.presets[idx];
                            _controller.ApplyPreset(p.id);
                            _hud.ShowToast("情景模式: " + p.name, p.brightness + "%", p.brightness / 100.0, bounds);
                        }
                        break;
                    }
            }
        }

        private static Drawing.Icon CreateThinkTrayIcon()
        {
            using (var bmp = new Drawing.Bitmap(64, 64))
            using (var g = Drawing.Graphics.FromImage(bmp))
            {
                g.SmoothingMode = Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.Clear(Drawing.Color.Transparent);

                using (var bgBrush = new Drawing.SolidBrush(Drawing.Color.FromArgb(255, 37, 99, 235)))
                using (var borderPen = new Drawing.Pen(Drawing.Color.FromArgb(255, 255, 255, 255), 3.5f))
                {
                    g.FillRectangle(bgBrush, 6, 10, 52, 36);
                    g.DrawRectangle(borderPen, 6, 10, 52, 36);
                }

                using (var standPen = new Drawing.Pen(Drawing.Color.FromArgb(255, 226, 232, 240), 4f))
                {
                    standPen.StartCap = Drawing.Drawing2D.LineCap.Round;
                    standPen.EndCap = Drawing.Drawing2D.LineCap.Round;
                    g.DrawLine(standPen, 16, 54, 48, 54);
                }

                using (var redBrush = new Drawing.SolidBrush(Drawing.Color.FromArgb(255, 244, 63, 94)))
                {
                    g.FillEllipse(redBrush, 39, 17, 12, 12);
                }

                using (var barPen = new Drawing.Pen(Drawing.Color.FromArgb(255, 255, 255, 255), 3.5f))
                {
                    barPen.StartCap = Drawing.Drawing2D.LineCap.Round;
                    barPen.EndCap = Drawing.Drawing2D.LineCap.Round;
                    g.DrawLine(barPen, 14, 35, 33, 35);
                }

                IntPtr hIcon = bmp.GetHicon();
                try
                {
                    return (Drawing.Icon)Drawing.Icon.FromHandle(hIcon).Clone();
                }
                finally
                {
                    DestroyIcon(hIcon);
                }
            }
        }

        public void Dispose()
        {
            UnregisterAllHotkeys();
            if (_messageSink != null)
            {
                _messageSink.Dispose();
                _messageSink = null;
            }
            if (_notifyIcon != null)
            {
                _notifyIcon.Visible = false;
                _notifyIcon.Dispose();
            }
            if (_customIcon != null) _customIcon.Dispose();
            if (_filterOverlay != null) _filterOverlay.Close();
            if (_window != null) _window.Close();
            if (_hud != null) _hud.Close();
        }
    }
}
