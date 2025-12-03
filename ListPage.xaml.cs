using System;
using Ciordas_Maya_Laborator7.Models;
using Ciordas_Maya_Laborator7.Data;
using System.Threading.Tasks;
namespace Ciordas_Maya_Laborator7;
using Ciordas_Maya_Laborator7.Models;


public partial class ListPage : ContentPage
{
	public ListPage()
	{
		InitializeComponent();
	}
    async void OnSaveButtonClicked(object sender, EventArgs e)
    {
        var slist = (ShopList)BindingContext;
        slist.Date = DateTime.UtcNow;
        await App.Database.SaveShopListAsync(slist);
        await Navigation.PopAsync();
    }
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        var shopl = (ShopList)BindingContext;
        listView.ItemsSource = await App.Database.GetListProductsAsync(shopl.ID);
    }

    async void OnDeleteButtonClicked(object sender, EventArgs e)
    {
        var slist = (ShopList)BindingContext;
        await App.Database.DeleteShopListAsync(slist);
        await Navigation.PopAsync();
    }
    async void OnContextDeleteClicked(object sender, EventArgs e)
    {
        var mi = (MenuItem)sender;
        var product = mi.CommandParameter as Product;
        if (product == null) return;

        var shopl = (ShopList)BindingContext;
        bool confirm = await DisplayAlert("Confirmare", "Ștergeți '{product.Description}' din lista curentă?", "Da", "Nu");
        if (!confirm) return;

        await App.Database.DeleteListProductByIdsAsync(shopl.ID, product.ID);

        
        listView.ItemsSource = await App.Database.GetListProductsAsync(shopl.ID);
    }
}