using KursClient.Models;
using KursClient.Services;
using KursClient.Utills;
using KursClient.Views;
using KursProjectISP31.Utills;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace KursClient.ViewModels
{
    public class WarehouseViewModel : ViewModelBase
    {
        private WarehouseService warehouseService;

        private ObservableCollection<Warehouse> warehouses;
        public ObservableCollection<Warehouse> Warehouses
        {
            get { return warehouses; }
            set
            {
                if (warehouses != value)
                {
                    warehouses = value;
                    OnPropertyChanged(nameof(Warehouses));
                }
            }
        }
        private string searchText;
        public string SearchText
        {
            get { return searchText; }
            set
            {
                searchText = value;
                OnPropertyChanged(nameof(SearchText));
            }
        }

        private Warehouse selectedWarehouse;
        public Warehouse SelectedWarehouse
        {
            get { return selectedWarehouse; }
            set
            {
                selectedWarehouse = value;
                OnPropertyChanged(nameof(SelectedWarehouse));
            }
        }

        public WarehouseViewModel()
        {
            warehouseService = new WarehouseService();
            Warehouses = new ObservableCollection<Warehouse>(warehouseService.GetAll());
        }

        private RelayCommand? addCommand;
        public RelayCommand AddCommand
        {
            get
            {
                return addCommand ??
                  (addCommand = new RelayCommand((o) =>
                  {
                      WarehouseWindow window = new WarehouseWindow(new Warehouse());
                      if (window.ShowDialog() == true)
                      {
                          warehouseService.Add(window.Warehouse);
                          warehouses.Add(window.Warehouse);
                      }
                  }));
            }
        }
        private RelayCommand? editCommand;
        public RelayCommand EditCommand
        {
            get
            {
                return editCommand ??
                  (editCommand = new RelayCommand((o) =>
                  {
                      Warehouse warehouse = (o as Warehouse)!;
                      WarehouseWindow window = new WarehouseWindow(warehouse);
                      if (window.ShowDialog() == true)
                      {
                          warehouseService.Update(window.Warehouse);
                      }
                  }));
            }
        }
        private RelayCommand? deleteCommand;
        public RelayCommand DeleteCommand
        {
            get
            {
                return deleteCommand ??
                  (deleteCommand = new RelayCommand((o) =>
                  {
                      Warehouse warehouse = (o as Warehouse)!;
                      MessageBoxResult result = MessageBox.Show("Вы действительно хотите удалить объект " + warehouse!.Surname + " " + warehouse.FirstName!.Substring(0, 1) + "." +
                          warehouse.LastName!.Substring(0, 1) + ".", "Удаление объекта", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                      if (result == MessageBoxResult.Yes)
                      {
                          warehouseService.Delete(warehouse);
                          warehouses.Remove(warehouse);
                      }
                  }));
            }
        }
        private RelayCommand? searchCommand;
        public RelayCommand SearchCommand
        {
            get
            {
                return searchCommand ??
                  (searchCommand = new RelayCommand((o) =>
                  {
                      if (String.IsNullOrEmpty(SearchText))
                      {
                          Warehouses = new ObservableCollection<Warehouse>(warehouseService.GetAll());
                      }
                      else
                      {
                          Warehouses = new ObservableCollection<Warehouse>(warehouseService.Search(SearchText));
                      }
                  }));
            }
        }
    }
}
