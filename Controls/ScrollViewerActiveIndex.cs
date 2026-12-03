using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Transactions;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Threading;

namespace PC_Music_Player.Controls
{
    public class ScrollViewerActiveIndex : ScrollViewer
    {
        public static readonly DirectProperty<ScrollViewerActiveIndex, int> ActiveIndexProperty =
        AvaloniaProperty.RegisterDirect<ScrollViewerActiveIndex, int>(nameof(ActiveIndex), o => o.ActiveIndex, (o, v) => o.ActiveIndex = v, unsetValue: 0, defaultBindingMode: Avalonia.Data.BindingMode.OneWay);

        private int _activeIndex;
        public int ActiveIndex
        {
            get => _activeIndex;
            set
            {
                if (SetAndRaise(ActiveIndexProperty, ref _activeIndex, value))
                {
                    Dispatcher.UIThread.Post(() =>
                    {
                        if (ChildItemsControl != null)
                        {
                            ChildItemsControl.ContainerFromIndex(value)?.BringIntoView();
                        }

                    }, DispatcherPriority.Loaded);
                }

            }
        }
        private ItemsControl? ChildItemsControl;
        protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
        {
            base.OnPropertyChanged(change);

            if (change.Property == ContentProperty)
            {
                if (change.NewValue is ItemsControl items)
                {
                    ChildItemsControl=items;
                }
            }
        }

        protected override Type StyleKeyOverride => typeof(ScrollViewer);
    }
}