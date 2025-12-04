using Microsoft.Maui.Devices.Sensors;
using Microsoft.Maui.Maps;
using TimarMirunaLab7.Models;

namespace TimarMirunaLab7;

public partial class ShopPage : ContentPage
{
    public ShopPage()
    {
        InitializeComponent();
    }

    async void OnSaveButtonClicked(object sender, EventArgs e)
    {
        var shop = (Shop)BindingContext;
        await App.Database.SaveShopAsync(shop);
        await Navigation.PopAsync();
    }
    async void OnDeleteButtonClicked(object sender, EventArgs e)
    {
        var shop = (Shop)BindingContext;

        bool answer = await DisplayAlert("Confirmare",
                                         $"Sigur dorești să ștergi magazinul \"{shop.ShopName}\"?",
                                         "Da", "Nu");

        if (!answer)
            return;

        await App.Database.DeleteShopAsync(shop);

        await DisplayAlert("Info", "Magazin șters cu succes!", "OK");

        await Navigation.PopAsync();
    }


    async void OnShowMapButtonClicked(object sender, EventArgs e)
    {
        var shop = (Shop)BindingContext;
        var address = shop.Adress;

#if WINDOWS || MACCATALYST
        // Nu există geocoding pe Windows/Mac fără Bing API key.
        var fallbackLocation = new Location(46.770439, 23.591423); // Cluj-Napoca

        await Map.OpenAsync(fallbackLocation, new MapLaunchOptions
        {
            Name = address
        });

        return;
#endif

        // Geocoding funcționează doar pe Android/iOS
        var locations = await Geocoding.GetLocationsAsync(address);
        var shopLocation = locations?.FirstOrDefault();

        if (shopLocation == null)
        {
            await DisplayAlert("Error", "Adresa nu a putut fi găsită.", "OK");
            return;
        }

        var myLocation = await Geolocation.GetLocationAsync();
        var distance = myLocation.CalculateDistance(shopLocation, DistanceUnits.Kilometers);

        if (distance < 5)
        {
            await DisplayAlert("Notificare",
                $"Ești aproape de magazinul: {address}", "OK");
        }

        await Map.OpenAsync(shopLocation, new MapLaunchOptions
        {
            Name = address
        });
    }
}
