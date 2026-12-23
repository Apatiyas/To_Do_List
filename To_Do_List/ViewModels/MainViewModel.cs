using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;
//using CommunityToolkit.Mvvm.Input;
using To_Do_List.Models;
using  To_Do_List.Commands;
namespace To_Do_List.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    public ObservableCollection<ToDoItem> Items { get;  } = new();
    
    [ObservableProperty]
    private ToDoItem? _selectedItem;

    [ObservableProperty]
    private string? _text;
    
   public RelayCommand AddCommand { get;  }
   public RelayCommand RemoveCommand { get;  }
  
   public MainViewModel()
   {
        

       AddCommand = new RelayCommand(_ => Add());
       RemoveCommand = new RelayCommand(_ => Remove());
      
   }


   private void Add()
   {
       Items.Add(new ToDoItem()
       {
           TackName = Text,
           IsDone = false
               
       });
   }

   private void Remove()
   {
       if (SelectedItem is null) return;
       Items.Remove(SelectedItem);
   }
   
  
}