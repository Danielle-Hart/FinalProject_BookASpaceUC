using FinalProject_BookASpaceUC.Models;
using FinalProject_BookASpaceUC.Services;

namespace FinalProject_BookASpaceUC.Views;

public partial class AvailableRoomsPage : ContentPage
{
    private readonly RoomService _roomService;
    private List<Room> _rooms;

    public AvailableRoomsPage()
    {
        InitializeComponent();

        _roomService = new RoomService();
        _rooms = _roomService.GetRooms();

        RoomsCollectionView.ItemsSource = _rooms;
    }

    private async void OnViewDetailsClicked(object sender, EventArgs e)
    {
        var button = sender as Button;
        var room = button?.BindingContext as Room;

        if (room != null)
        {
            await Navigation.PushAsync(new RoomDetailsPage(room));
        }
    }
}