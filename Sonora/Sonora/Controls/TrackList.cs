using System.Globalization;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Collections.Specialized;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Input;
using Sonora.ViewModels;

namespace Sonora.Controls;

public partial class TrackList : Control {
    private bool _pointerPressed = false;

    private IBrush _backgroundBrush;
    private IBrush _foregroundBrush;
    private IBrush _separatorBrush;
    private Pen _foregroundPen;
    private Pen _separatorPen;
    private StreamGeometry _ellipsisIcon;
    private StreamGeometry _chevronRightIcon;
    private TranslateTransform _translate;
    private ScaleTransform _scale;
    private Cursor _resizeCursor;

    [GeneratedDirectProperty]
    public partial ScrollBar? HScroll { get; set; }

    [GeneratedDirectProperty]
    public partial ScrollBar? VScroll { get; set; }

    [GeneratedDirectProperty]
    public partial ScrollSizer? ScrollSizer { get; set; }

    private PlaylistViewModel ViewModel => (PlaylistViewModel)DataContext!;

    [MemberNotNull(nameof(_backgroundBrush),
                   nameof(_foregroundBrush), nameof(_separatorBrush),
                   nameof(_foregroundPen), nameof(_separatorPen))]
    private void RefreshResources() {
        _backgroundBrush = GetResource<IBrush>("SystemControlBackgroundChromeMediumLowBrush");
        _foregroundBrush = GetResource<IBrush>("TextControlForeground");
        _separatorBrush = GetResource<IBrush>("ButtonBorderBrush");
        _foregroundPen = new Pen(_foregroundBrush);
        _separatorPen = new Pen(_separatorBrush);
    }

    private void GetRowInfo(out int startRow, out double yOffset,
                            out double height) {
        var rowHeight = Playlist.DefaultTrackHeight;
        var rowsOnScreen = Math.Min(
            Bounds.Height / rowHeight,
            ViewModel.Tracks.Count
        );
        var startRowDbl = ViewModel.VerticalOffset
            * (ViewModel.Tracks.Count - rowsOnScreen);
        startRow = (int)Math.Floor(startRowDbl);
        yOffset = ((double)startRow - startRowDbl) * rowHeight;
        height = Math.Min(
            Bounds.Height,
            rowsOnScreen * Playlist.DefaultTrackHeight
        );
    }

    public TrackList() {
        RefreshResources();
        _ellipsisIcon = GetResource<StreamGeometry>("ellipsisIcon");
        _chevronRightIcon = GetResource<StreamGeometry>("chevronRightIcon");
        _resizeCursor = new Cursor(StandardCursorType.SizeNorthSouth);
        _translate = new();
        _scale = new();
    }

    private void OnThemeVariantChanged(object? sender, EventArgs e) {
        RefreshResources();
        this.InvalidateVisual();
    }

    private void OnPropertyChanged(object? sender, PropertyChangedEventArgs e) {
        if (e.PropertyName == nameof(ViewModel.VerticalScale)
            || e.PropertyName == nameof(ViewModel.VerticalOffset)) {
            InvalidateVisual();
        }
        // else if tracks changed...
    }

    private void OnCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e) {
        switch (e.Action) {
        case NotifyCollectionChangedAction.Add:
        case NotifyCollectionChangedAction.Remove:
        case NotifyCollectionChangedAction.Replace:
        case NotifyCollectionChangedAction.Move:
        case NotifyCollectionChangedAction.Reset:
            InvalidateVisual();
            break;
        }
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e) {
        Application.Current!.ActualThemeVariantChanged += OnThemeVariantChanged;
        ViewModel.PropertyChanged += OnPropertyChanged;
        ViewModel.Tracks.CollectionChanged += OnCollectionChanged;
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e) {
        Application.Current!.ActualThemeVariantChanged -= OnThemeVariantChanged;
        ViewModel.PropertyChanged -= OnPropertyChanged;
        ViewModel.Tracks.CollectionChanged -= OnCollectionChanged;
    }

    protected override void OnPointerMoved(PointerEventArgs e) {
        if (ViewModel is null) {
            return;
        }
        var pt = e.GetPosition(relativeTo: this);
        // TODO: Account for track resizing.
        GetRowInfo(out var startRow, out var yOffset, out _);
        var track = (int)((pt.Y - yOffset) / Playlist.DefaultTrackHeight);
        var trackY = (int)((pt.Y - yOffset) % Playlist.DefaultTrackHeight);
        if (track >= ViewModel.Tracks.Count) {
            this.Cursor = Cursor.Default;
            return;
        }
        if (trackY > Playlist.DefaultTrackHeight - 10) {
            this.Cursor = this._resizeCursor;
        } else {
            this.Cursor = Cursor.Default;
        }
    }

    protected override void OnPointerExited(PointerEventArgs e) {
        _pointerPressed = false;
    }

    protected override void OnPointerPressed(PointerPressedEventArgs e) {
        if (ViewModel is null) {
            return;
        }

        _pointerPressed = true;
    }

    protected override void OnPointerReleased(PointerReleasedEventArgs e) {
        if (_pointerPressed) {
            _pointerPressed = false;
            InvalidateVisual();
        }

        var pt = e.GetPosition(relativeTo: this);
        // TODO: Account for track resizing.
        GetRowInfo(out var startRow, out var yOffset, out _);
        var track = (int)((pt.Y - yOffset) / Playlist.DefaultTrackHeight)
            + startRow;
        if (track >= ViewModel.Tracks.Count) {
            return;
        } else if (track == ViewModel.SelectedIndex) {
            ViewModel.SelectedIndex = -1;
        } else {
            ViewModel.SelectedIndex = track;
        }
        InvalidateVisual();
    }

    protected override void OnPointerWheelChanged(PointerWheelEventArgs e) {
        if (e.Delta.Y != 0) {
            if (e.KeyModifiers.HasFlag(KeyModifiers.Shift)) {
                HScroll?.ScrollBy(-e.Delta.Y);
            } else if (e.KeyModifiers.HasFlag(KeyModifiers.Control)) {
                HScroll?.ZoomAt(e.GetPosition(this).X, -e.Delta.Y);
            } else if (e.KeyModifiers.HasFlag(KeyModifiers.Alt)) {
                ScrollSizer?.OffsetSize(-e.Delta.Y);
            } else {
                VScroll?.ScrollBy(-e.Delta.Y);
            }
        }
        if (e.Delta.X != 0) {
            HScroll?.ScrollBy(-e.Delta.X);
        }
    }

    public override void Render(DrawingContext context) {
        if (ViewModel is null) {
            return;
        }

        GetRowInfo(out var startRow, out var yOffset, out var height);

        context.DrawRectangle(_backgroundBrush, null,
                              new Rect(0, 0, Bounds.Width, Bounds.Height));

        bool first = true;
        for (int i = startRow; i < ViewModel.Tracks.Count; ++i) {
            var text = new FormattedText(
                ViewModel.Tracks[i].Name,
                CultureInfo.CurrentCulture,
                FlowDirection.LeftToRight,
                Typeface.Default,
                12,
                _foregroundBrush
            );

            var y = (i - startRow) * Playlist.DefaultTrackHeight + yOffset;
            if (y >= Bounds.Height) {
                break;
            }

            if (i == ViewModel.SelectedIndex) {
                _translate.X = 0;
                _translate.Y = y + 3;
                _scale.ScaleX = 0.75;
                _scale.ScaleY = 0.75;
                using (var state1 = context.PushTransform(_translate.Value))
                using (var state2 = context.PushTransform(_scale.Value)) {
                    context.DrawGeometry(null, _foregroundPen, _chevronRightIcon);
                }
                context.DrawText(text, new(0 + 16, y + 4));
            } else {
                context.DrawText(text, new(4, y + 4));
            }

            _translate.X = 3;
            _translate.Y = y + Playlist.DefaultTrackHeight - 15;
            _scale.ScaleX = 1.5;
            _scale.ScaleY = 1.5;
            using (var state = context.PushTransform(_translate.Value))
            using (var state2 = context.PushTransform(_scale.Value)) {
                context.DrawGeometry(null, _separatorPen, _ellipsisIcon);
            }

            if (first) {
                first = false;
                // top
                context.DrawLine(
                    _separatorPen,
                    new(0, y),
                    new(Bounds.Width, y)
                );
            }
            // left
            context.DrawLine(
                _separatorPen,
                new(0, y),
                new(0, y + Playlist.DefaultTrackHeight)
            );
            // bottom
            context.DrawLine(
                _separatorPen,
                new(0, y + Playlist.DefaultTrackHeight),
                new(Bounds.Width, y + Playlist.DefaultTrackHeight)
            );
        }
    }
}
