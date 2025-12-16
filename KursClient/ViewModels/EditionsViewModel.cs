using KursClient.Models;
using KursClient.Services;
using KursClient.Utills;
using KursClient.Views;
using KursProjectISP31.Utills;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace KursClient.ViewModels
{
    public class EditionsViewModel : ViewModelBase
    {
        private ObservableCollection<Edition> editions;
        public ObservableCollection<Edition> Editions
        {
            get { return editions; }
            set
            {
                if (editions != value)
                {
                    editions = value;
                    OnPropertyChanged(nameof(Editions));
                }
            }
        }
        public List<Warehouse> warehouseList;
        public WarehouseService warehouseService;
        public EditionService editionService;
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
        public EditionsViewModel()
        {
            warehouseService = new WarehouseService();
            editionService = new EditionService();
            Editions = new ObservableCollection<Edition>((IEnumerable<Edition>)editionService.GetAll());
            warehouseList = warehouseService.GetAll();
        }

        private RelayCommand? addCommand;
        public RelayCommand AddCommand
        {
            get
            {
                return addCommand ??
                  (addCommand = new RelayCommand((o) =>
                  {
                      EditionWindow window = new EditionWindow(new Edition());
                      if (window.ShowDialog() == true)
                      {
                          editionService.Add(window.ThisEdition);
                          Editions.Add(window.ThisEdition);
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
                          Editions = new ObservableCollection<Edition>((IEnumerable<Edition>)editionService.GetAll());
                      }
                      else
                      {
                          Editions = new ObservableCollection<Edition>((IEnumerable<Edition>)editionService.Search(SearchText));
                      }
                  }));
            }
        }
    }
}
