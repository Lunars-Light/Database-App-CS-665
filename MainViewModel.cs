using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace MauiDataBase_APP_non_example.ViewModels
{
    [QueryProperty(nameof(User_id), "User_id")]
    public partial class MainViewModel : ObservableObject
    {
        SQLiteDatabaseContents databaseContents;

        [ObservableProperty] ObservableCollection<Achievement> items = new();
        [ObservableProperty] ObservableCollection<string> details;
        [ObservableProperty] string text;
        [ObservableProperty] string user_id;
        [ObservableProperty] string numberText;
        [ObservableProperty] string frequencyText;

        public MainViewModel()
        {
            databaseContents = new SQLiteDatabaseContents();
            Items = new ObservableCollection<Achievement>();

            // Check if the database has any achievements.
            Console.WriteLine($"Check please {databaseContents.GetAchievementAsync() != null}");
        }

        // This function is used to refresh the list of achievements from the database.
        [RelayCommand]
        public async Task Refresh()
        {
            var all = await databaseContents.GetAllAchievements(user_id);
            Items = new ObservableCollection<Achievement>(all);
            //numberText = Items.Count.ToString();
            NumberText = (await databaseContents.GetUserAchievementsCount(user_id)).ToString();
            FrequencyText = (await databaseContents.GetUserAchievementFrequencyPerDayAsync(user_id)).ToString("0.00");
            Console.WriteLine($"Items refreshed successfully. Count: {Items.Count}");
        }

        [RelayCommand]
        async Task GoBack()
        {
            Items = new ObservableCollection<Achievement>();
            await Shell.Current.GoToAsync("..");
        }

        [RelayCommand]
        async Task Add()
        {
            if (string.IsNullOrWhiteSpace(Text))
                return;

            static string NewId() => Guid.NewGuid().ToString("N")[..10];
            var achievement = new Achievement
            {
                Achievement_id = NewId(),
                Achievement_name = Text,
                Achievement_genre = "Nada"
            };
            Console.WriteLine("Achievement added successfully.");

            var userAchievement = new User_Achievement
            {
                id = NewId(),
                User_id = User_id,
                Achievement_id = achievement.Achievement_id,
                Value_of_achievement = 0.0f,
                DateAchieved = DateTime.Now,
                Achievement_frequency_per_day = 0.0f
            };

            await databaseContents.AddAchievementAsync(achievement);
            await databaseContents.AddUserAchievementAsync(userAchievement);
            Items.Add(achievement);
            NumberText = (await databaseContents.GetUserAchievementsCount(user_id)).ToString();
            Text = string.Empty;
        }

        [RelayCommand]
        // This functions deletes an achievement from the database based on its ID and removes it from the list of items.
        async Task Delete(Achievement achievement)
        {
            if (achievement == null)
                return;
            await databaseContents.DeleteAchievementAsync(achievement);
            Items.Remove(achievement);
            await databaseContents.DeleteUserAchievementAsync(await databaseContents.GetUserAchievementAsync(User_id, achievement.Achievement_id));
            NumberText = (await databaseContents.GetUserAchievementsCount(user_id)).ToString();
            Console.WriteLine($"Achievement with ID {achievement.Achievement_id} deleted successfully.");
        }

        // This function is used to navigate to the detail page of a specific achievement when it is tapped.
        [RelayCommand]
        async Task Tap(Achievement achievement)
        {
            if (achievement == null)
                return;
            User_Achievement userAchievement = await databaseContents.GetUserAchievementAsync(User_id, achievement.Achievement_id);
            await Shell.Current.GoToAsync($"{nameof(DetailPage)}?Achievement_id={Uri.EscapeDataString(achievement.Achievement_id)}&Text={Uri.EscapeDataString(achievement.Achievement_name)}&UserAchievmentID={Uri.EscapeDataString(userAchievement.id)}");
        }
    }
}
