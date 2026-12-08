using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ShopList.Maui.Data;
using ShopList.Maui.Models;
using ShopList.Maui.Views;

namespace ShopList.Maui.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        [ObservableProperty]
        private ObservableCollection<ShopListItem> _items;

        public MainViewModel()
        {
            //Items = new ObservableCollection<ShopListItem>();
            LoadItems();
        }

        private async Task LoadItems()
        {
            //Items.Add(new ShopListItem
            //{
            //    Nombre = "Leche",
            //    Cantidad = 2,
            //    Comprado = false
            //});

            //Items.Add(new ShopListItem
            //{
            //    Nombre = "Pan",
            //    Cantidad = 1,
            //    Comprado = true 
            //});

            //Items.Add(new ShopListItem
            //{
            //    Nombre = "Harina",
            //    Cantidad = 3,
            //    Comprado = false
            //});

            var allItems = await AppSQLiteDatabase.GetAllAsync();
            Items = new ObservableCollection<ShopListItem>(allItems);
        }

        [RelayCommand]
        private async Task ShowItemDetailFormAsync(ShopListItem item)
        {
            await Shell.Current.GoToAsync(nameof(ItemDetailPage), new Dictionary<string, object>
            {
                { "Item", item }   
            });
        }

        [RelayCommand]
        private async Task ShowNewItemFormAsync()
        {
            await Shell.Current.GoToAsync(nameof(EditShopListItemPage), new Dictionary<string, object>
            {
                { "Item", new ShopListItem() },
                { "ParentRefreshAction", RefreshAddedAsync }
            });
        }

        public async Task RefreshAddedAsync(ShopListItem addedItem)
        {
            if (addedItem is not null)
            {
                Items.Add(addedItem);
            }
        }
    }
}
