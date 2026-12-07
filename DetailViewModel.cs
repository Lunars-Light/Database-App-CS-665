using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace MauiDataBase_APP_non_example.ViewModels
{
    [QueryProperty(nameof(Text), "Text")]
    [QueryProperty(nameof(Achievement_id), "Achievement_id")]
    [QueryProperty(nameof(UserAchievmentID), "UserAchievmentID")]

    public partial class DetailViewModel : ObservableObject
    {
        SQLiteDatabaseContents databaseContents;

        [ObservableProperty] string text;
        [ObservableProperty] string currentGenre;
        [ObservableProperty] string currentValue;
        [ObservableProperty] string genreText;
        [ObservableProperty] string valueText;
        [ObservableProperty] string achievement_id;
        [ObservableProperty] string userAchievmentID;
        [ObservableProperty] string currentDate;

        public DetailViewModel(SQLiteDatabaseContents databaseContents)
        {
            this.databaseContents = databaseContents;
        }

        public async Task Refresh()
        {
            if (string.IsNullOrWhiteSpace(Achievement_id))
                return;
            var achievement = await databaseContents.GetAchievementAsync(Achievement_id);
            CurrentGenre = achievement.Achievement_genre;
            CurrentValue = (await databaseContents.GetUserAchievementAsync(userAchievmentID)).Value_of_achievement.ToString();
            CurrentDate = (await databaseContents.GetUserAchievementAsync(userAchievmentID)).DateAchieved.ToString();
            Console.WriteLine($"Genre refreshed successfully");
        }

        [RelayCommand]
        async Task GoBack()
        {
            await Shell.Current.GoToAsync("..");
        }

        [RelayCommand]
        async Task AddGenre()
        {
            if (string.IsNullOrWhiteSpace(GenreText))
                return;
            await databaseContents.AddAchievmentGenre(Achievement_id, GenreText);
            CurrentGenre = GenreText;
            Console.WriteLine($"Genre added: {GenreText}");
            GenreText = string.Empty;
        }

        [RelayCommand]
        async Task AddValue()
        {
            if (string.IsNullOrWhiteSpace(ValueText))
                return;
            if (!float.TryParse(ValueText, out float parsedValue) || valueText.Length >= 4)
            {
                Console.WriteLine($"Invalid Text: {ValueText}");
                return;
            }
            await databaseContents.AddUserAchievementValue(userAchievmentID, float.Parse(ValueText));
            Console.WriteLine($"Value added: {ValueText}");
            CurrentValue = ValueText;
            ValueText = string.Empty;
        }

        [RelayCommand]
        async Task DeleteGenre(string genre)
        {
            //ADD SHIT
        }
    }
}
