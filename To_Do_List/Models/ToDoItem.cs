using System.ComponentModel;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;

namespace To_Do_List.Models;

public partial class ToDoItem : ObservableObject
{
    [ObservableProperty] private string tackName = "";

    [ObservableProperty] private bool isDone;
}