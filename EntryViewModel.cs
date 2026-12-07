using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Text;
using static System.Net.Mime.MediaTypeNames;

namespace MauiDataBase_APP_non_example.ViewModels
{
    public partial class EntryViewModel : ObservableObject
    {
        SQLiteDatabaseContents databaseContents;

        [ObservableProperty] string userID;
        [ObservableProperty] string userNickname;

        public EntryViewModel(SQLiteDatabaseContents databaseContents)
        {
            this.databaseContents = databaseContents;
        }
        // Add check for already user!!!!!!!!!
        [RelayCommand]
        public async Task Add()
        {
            if (string.IsNullOrWhiteSpace(UserID) || UserID.Length != 6)
                return;
            if (await databaseContents.FindUserAsync(UserID))
            {
                Console.WriteLine("User already exists!");
                await Shell.Current.GoToAsync($"{nameof(MainPage)}?User_id={Uri.EscapeDataString(UserID)}");
                return;
            }
            if (string.IsNullOrWhiteSpace(UserNickname))
                UserNickname = "No Name Weirdo";

            Console.WriteLine("CHECK PLEASE!");
            //static string NewId() => Guid.NewGuid().ToString("N")[..6];
            var user = new User
            {
                User_id = UserID,
                User_nickname = UserNickname,
                Number_of_achievements = 0
            };
            await databaseContents.AddUserAsync(user);
            Console.WriteLine($"User added successfully: {UserNickname} with ID: {UserID}");
            UserID = string.Empty;
            UserNickname = string.Empty;

            await Shell.Current.GoToAsync($"{nameof(MainPage)}?User_id={Uri.EscapeDataString(UserID)}");
        }
    }
}
