using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using oopPraktika.Models;
using oopPraktika.ViewModels;

namespace oopPraktika.Views;

public partial class ConstructorView : UserControl
{
    private Point _dragStartPoint;

    public ConstructorView()
    {
        InitializeComponent();
    }

    private void AvailableList_PreviewMouseMove(object sender, MouseEventArgs e)
    {
        if (e.LeftButton != MouseButtonState.Pressed) return;
        var listBox = (ListBox)sender;
        var pos = e.GetPosition(listBox);
        if (Math.Abs(pos.X - _dragStartPoint.X) < 4 && Math.Abs(pos.Y - _dragStartPoint.Y) < 4) return;

        if (listBox.SelectedItem is Exercise exercise)
            DragDrop.DoDragDrop(listBox, exercise, DragDropEffects.Copy);
    }

    protected override void OnPreviewMouseLeftButtonDown(MouseButtonEventArgs e)
    {
        base.OnPreviewMouseLeftButtonDown(e);
        _dragStartPoint = e.GetPosition(this);
    }

    private void WorkoutList_PreviewMouseMove(object sender, MouseEventArgs e)
    {
        if (e.LeftButton != MouseButtonState.Pressed) return;
        var listBox = (ListBox)sender;
        var pos = e.GetPosition(listBox);
        if (Math.Abs(pos.X - _dragStartPoint.X) < 4 && Math.Abs(pos.Y - _dragStartPoint.Y) < 4) return;

        if (listBox.SelectedItem is WorkoutExercise item)
            DragDrop.DoDragDrop(listBox, item, DragDropEffects.Move);
    }

    private void WorkoutList_DragOver(object sender, DragEventArgs e)
    {
        if (e.Data.GetDataPresent(typeof(Exercise)) || e.Data.GetDataPresent(typeof(WorkoutExercise)))
            e.Effects = DragDropEffects.Copy | DragDropEffects.Move;
        else
            e.Effects = DragDropEffects.None;
        e.Handled = true;
    }

    private void WorkoutList_Drop(object sender, DragEventArgs e)
    {
        if (DataContext is not ConstructorViewModel vm) return;

        if (e.Data.GetDataPresent(typeof(Exercise)))
        {
            var exercise = (Exercise)e.Data.GetData(typeof(Exercise))!;
            vm.SelectedAvailableExercise = exercise;
            vm.AddExerciseCommand.Execute(null);
            return;
        }

        if (e.Data.GetDataPresent(typeof(WorkoutExercise)))
        {
            var dropped = (WorkoutExercise)e.Data.GetData(typeof(WorkoutExercise))!;
            var listBox = (ListBox)sender;
            var target = GetItemIndex(listBox, e.GetPosition(listBox));
            var source = vm.WorkoutExercises.IndexOf(dropped);
            if (source >= 0 && target >= 0 && source != target)
                vm.ReorderExercises(source, target);
        }
    }

    private static int GetItemIndex(ListBox listBox, Point position)
    {
        for (int i = 0; i < listBox.Items.Count; i++)
        {
            var item = listBox.ItemContainerGenerator.ContainerFromIndex(i) as ListBoxItem;
            if (item != null)
            {
                var bounds = item.TransformToAncestor(listBox).TransformBounds(new Rect(item.RenderSize));
                if (bounds.Contains(position))
                    return i;
            }
        }
        return listBox.Items.Count - 1;
    }
}
