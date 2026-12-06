using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;

namespace WpfApp4
{
    internal static class KeyboardNavigationBehavior
    {
        internal static void Enable(Window window)
        {
            KeyboardNavigation.SetTabNavigation(window, KeyboardNavigationMode.Cycle);
            window.PreviewKeyDown += OnPreviewKeyDown;
        }

        private static void OnPreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Handled || sender is not Window window)
                return;

            IInputElement? focused = Keyboard.FocusedElement;

            // Left and Right always move between the window's DataGrids,
            // even when focus is currently in a textbox, button, or another control.
            if (e.Key is Key.Left or Key.Right)
            {
                if (MoveBetweenDataGrids(window, focused, e.Key == Key.Right))
                    e.Handled = true;
                return;
            }

            if (e.Key == Key.Enter)
            {
                if (focused is ComboBox { IsDropDownOpen: true })
                    return;

                if (focused is TextBox { AcceptsReturn: true })
                    return;

                if (focused is ButtonBase button)
                {
                    if (button.IsEnabled && button.IsVisible)
                    {
                        e.Handled = true;
                        button.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent, button));
                    }
                    return;
                }

                if (focused is UIElement element)
                {
                    e.Handled = element.MoveFocus(
                        new TraversalRequest(FocusNavigationDirection.Next));
                    return;
                }
            }

            FocusNavigationDirection? direction = e.Key switch
            {
                Key.Left => FocusNavigationDirection.Left,
                Key.Up => FocusNavigationDirection.Up,
                Key.Right => FocusNavigationDirection.Right,
                Key.Down => FocusNavigationDirection.Down,
                _ => null
            };

            if (direction is null || focused is not DependencyObject current)
                return;

            // Inputs and lists keep their normal arrow-key behavior.
            if (focused is TextBoxBase or PasswordBox or Selector or DatePicker or Slider)
                return;

            // A cell editor inside a DataGrid also keeps its normal behavior.
            if (FindAncestor<DataGrid>(current) is not null)
                return;

            FrameworkElement? currentControl = FindFocusableAncestor(current, window);
            if (currentControl is null || !TryGetBounds(currentControl, window, out Rect currentBounds))
                return;

            FrameworkElement? target = FindFocusableControls(window)
                .Where(candidate => !ReferenceEquals(candidate, currentControl))
                .Select(candidate => new
                {
                    Element = candidate,
                    HasBounds = TryGetBounds(candidate, window, out Rect bounds),
                    Bounds = bounds
                })
                .Where(candidate => candidate.HasBounds && IsInDirection(currentBounds, candidate.Bounds, direction.Value))
                .OrderBy(candidate => GetDistanceScore(currentBounds, candidate.Bounds, direction.Value))
                .Select(candidate => candidate.Element)
                .FirstOrDefault();

            if (target?.Focus() == true)
                e.Handled = true;
        }

        private static bool MoveBetweenDataGrids(Window window, IInputElement? focused, bool forward)
        {
            List<DataGrid> grids = FindDataGrids(window)
                .Where(grid => grid.IsEnabled)
                .ToList();

            if (grids.Count == 0)
                return false;

            DependencyObject? focusedObject = focused as DependencyObject;
            DataGrid? currentGrid = focusedObject is null ? null : FindAncestor<DataGrid>(focusedObject);
            int currentIndex = currentGrid is null ? -1 : grids.IndexOf(currentGrid);

            // If focus is outside a DataGrid, use the grid in the focused tab,
            // then fall back to the currently selected tab's grid.
            if (currentIndex < 0 && focusedObject is not null)
            {
                TabItem? focusedTab = FindAncestor<TabItem>(focusedObject);
                currentIndex = FindGridIndexForTab(grids, focusedTab);
            }

            if (currentIndex < 0)
            {
                foreach (TabControl tabControl in FindTabControls(window))
                {
                    if (tabControl.SelectedItem is TabItem selectedTab)
                    {
                        currentIndex = FindGridIndexForTab(grids, selectedTab);
                        if (currentIndex >= 0)
                            break;
                    }
                }
            }

            int targetIndex = currentIndex < 0
                ? (forward ? 0 : grids.Count - 1)
                : (currentIndex + (forward ? 1 : grids.Count - 1)) % grids.Count;

            DataGrid target = grids[targetIndex];
            TabItem? targetTab = FindAncestor<TabItem>(target);
            TabControl? targetTabControl = targetTab is null ? null : FindAncestor<TabControl>(targetTab);

            if (targetTabControl is not null && !ReferenceEquals(targetTabControl.SelectedItem, targetTab))
                targetTabControl.SelectedItem = targetTab;

            // Inactive tab content is attached after selection changes.
            target.Dispatcher.BeginInvoke(DispatcherPriority.Loaded, new Action(() =>
            {
                if (target.IsVisible && target.IsEnabled)
                    target.Focus();
            }));

            return true;
        }

        private static int FindGridIndexForTab(IReadOnlyList<DataGrid> grids, TabItem? tab)
        {
            if (tab is null)
                return -1;

            for (int i = 0; i < grids.Count; i++)
            {
                if (ReferenceEquals(FindAncestor<TabItem>(grids[i]), tab))
                    return i;
            }

            return -1;
        }

        private static IEnumerable<DataGrid> FindDataGrids(DependencyObject root)
        {
            var visited = new HashSet<DependencyObject>();
            var results = new List<DataGrid>();
            CollectControls(root, visited, results);
            return results;
        }

        private static void CollectControls(
            DependencyObject parent,
            HashSet<DependencyObject> visited,
            List<DataGrid> grids)
        {
            if (!visited.Add(parent))
                return;

            if (parent is DataGrid grid)
            {
                grids.Add(grid);
                return;
            }

            // Logical traversal also sees the content of inactive TabItems.
            foreach (object child in LogicalTreeHelper.GetChildren(parent))
            {
                if (child is DependencyObject dependencyChild)
                    CollectControls(dependencyChild, visited, grids);
            }

            if (parent is Visual or System.Windows.Media.Media3D.Visual3D)
            {
                int childCount = VisualTreeHelper.GetChildrenCount(parent);
                for (int i = 0; i < childCount; i++)
                    CollectControls(VisualTreeHelper.GetChild(parent, i), visited, grids);
            }
        }

        private static IEnumerable<TabControl> FindTabControls(DependencyObject root)
        {
            var visited = new HashSet<DependencyObject>();
            var results = new List<TabControl>();
            CollectTabControls(root, visited, results);
            return results;
        }

        private static void CollectTabControls(
            DependencyObject parent,
            HashSet<DependencyObject> visited,
            List<TabControl> tabControls)
        {
            if (!visited.Add(parent))
                return;

            if (parent is TabControl tabControl)
                tabControls.Add(tabControl);

            foreach (object child in LogicalTreeHelper.GetChildren(parent))
            {
                if (child is DependencyObject dependencyChild)
                    CollectTabControls(dependencyChild, visited, tabControls);
            }

            if (parent is Visual or System.Windows.Media.Media3D.Visual3D)
            {
                int childCount = VisualTreeHelper.GetChildrenCount(parent);
                for (int i = 0; i < childCount; i++)
                    CollectTabControls(VisualTreeHelper.GetChild(parent, i), visited, tabControls);
            }
        }

        private static IEnumerable<FrameworkElement> FindFocusableControls(DependencyObject parent)
        {
            int childCount = VisualTreeHelper.GetChildrenCount(parent);
            for (int i = 0; i < childCount; i++)
            {
                DependencyObject child = VisualTreeHelper.GetChild(parent, i);
                if (child is FrameworkElement element &&
                    element.Focusable &&
                    KeyboardNavigation.GetIsTabStop(element) &&
                    element.IsEnabled &&
                    element.IsVisible)
                {
                    yield return element;
                }

                // Treat a DataGrid as one control; its cells use their own navigation.
                if (child is not DataGrid)
                {
                    foreach (FrameworkElement descendant in FindFocusableControls(child))
                        yield return descendant;
                }
            }
        }

        private static FrameworkElement? FindFocusableAncestor(DependencyObject current, DependencyObject stopAt)
        {
            while (!ReferenceEquals(current, stopAt))
            {
                if (current is FrameworkElement element &&
                    element.Focusable &&
                    KeyboardNavigation.GetIsTabStop(element))
                {
                    return element;
                }

                DependencyObject? parent = GetParent(current);
                if (parent is null)
                    return null;
                current = parent;
            }

            return stopAt as FrameworkElement;
        }

        private static T? FindAncestor<T>(DependencyObject current) where T : DependencyObject
        {
            while (true)
            {
                if (current is T match)
                    return match;

                DependencyObject? parent = GetParent(current);
                if (parent is null)
                    return null;
                current = parent;
            }
        }

        private static DependencyObject? GetParent(DependencyObject child)
        {
            DependencyObject? visualParent = child is Visual or System.Windows.Media.Media3D.Visual3D
                ? VisualTreeHelper.GetParent(child)
                : null;
            return visualParent ?? LogicalTreeHelper.GetParent(child);
        }

        private static bool TryGetBounds(FrameworkElement element, Window window, out Rect bounds)
        {
            bounds = Rect.Empty;
            if (!element.IsVisible || element.ActualWidth <= 0 || element.ActualHeight <= 0)
                return false;

            try
            {
                bounds = element.TransformToAncestor(window).TransformBounds(
                    new Rect(0, 0, element.ActualWidth, element.ActualHeight));
                return !bounds.IsEmpty;
            }
            catch (InvalidOperationException)
            {
                return false;
            }
        }

        private static bool IsInDirection(Rect current, Rect candidate, FocusNavigationDirection direction)
        {
            Point from = new(current.Left + current.Width / 2, current.Top + current.Height / 2);
            Point to = new(candidate.Left + candidate.Width / 2, candidate.Top + candidate.Height / 2);

            return direction switch
            {
                FocusNavigationDirection.Left => to.X < from.X,
                FocusNavigationDirection.Up => to.Y < from.Y,
                FocusNavigationDirection.Right => to.X > from.X,
                FocusNavigationDirection.Down => to.Y > from.Y,
                _ => false
            };
        }

        private static double GetDistanceScore(Rect current, Rect candidate, FocusNavigationDirection direction)
        {
            double dx = candidate.Left + candidate.Width / 2 - (current.Left + current.Width / 2);
            double dy = candidate.Top + candidate.Height / 2 - (current.Top + current.Height / 2);
            double primary = direction is FocusNavigationDirection.Left or FocusNavigationDirection.Right
                ? Math.Abs(dx)
                : Math.Abs(dy);
            double crossAxis = direction is FocusNavigationDirection.Left or FocusNavigationDirection.Right
                ? Math.Abs(dy)
                : Math.Abs(dx);

            return primary + crossAxis * 2;
        }
    }
}
