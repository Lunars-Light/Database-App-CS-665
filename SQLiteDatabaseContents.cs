using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace MauiDataBase_APP_non_example
{
    // This class represents User table in the database.
    public class User
    {
        [PrimaryKey, Unique, MaxLength(6)]
        public string User_id { get; set; }
        public string User_nickname { get; set; }
        public int Number_of_achievements { get; set; }
    }

    // This class represents Achievement table in the database.
    public class Achievement
    {
        [PrimaryKey, Unique, MaxLength(10)]
        public string Achievement_id { get; set; }

        public string Achievement_name { get; set; }
        public string Achievement_genre { get; set; }
    }

    // This class represents User_Achievement table in the database.
    public class User_Achievement
    {
        [PrimaryKey, Unique, MaxLength(6)]
        public string User_id { get; set; }
        [PrimaryKey, Unique, MaxLength(10)]
        public string Achievement_id { get; set; }

        public float Value_of_achievement { get; set; }
        [PrimaryKey]
        public DateTime DateAchieved { get; set; }

        public float Achievement_frequency_per_day { get; set; }
    }


    public class SQLiteDatabaseContents
    {
        // Where the database will be stored on the device.
        const string DatabaseFilename = "sqlDatabase.db3";
        static string DatabasePath => Path.Combine(FileSystem.AppDataDirectory, DatabaseFilename);
        const SQLite.SQLiteOpenFlags Flags =
              SQLite.SQLiteOpenFlags.ReadWrite |
              SQLite.SQLiteOpenFlags.Create;
        SQLiteAsyncConnection Database;

        async Task Init()
        {
            if (Database is not null)
                return;
            Database = new SQLiteAsyncConnection(DatabasePath, Flags);
            await Database.CreateTableAsync<Achievement>();
        }

        // delete probs
        public async Task<List<Achievement>> GetAllAchievements()
        {
            await Init();
            return await Database.Table<Achievement>().ToListAsync();
        }

        // This function is used to get a specific achievement from the database.
        public async Task<Achievement> GetAchievementAsync(string achievementId)
        {
            await Init();
            //return await Database.Table<Achievement>().Where(i => i.Achievement_id == achievementId).FirstOrDefaultAsync();
            return await Database.FindAsync<Achievement>(achievementId);
        }

        // This functions gets a list of achievement IDs from the database based on a list of achievement names.
        public async Task<List<string>> GetAchievementIDsAsync()
        {
            await Init();
            var achievements = await Database.Table<Achievement>().ToListAsync();
            return achievements.Select(a => a.Achievement_id).ToList();
        }

        // This function only gets achievment_name from the database, and returns a list of strings.
        public async Task<List<string>> GetAchievementNamesAsync()
        {
            await Init();
            var achievements = await Database.Table<Achievement>().ToListAsync();
            return achievements.Select(a => a.Achievement_name).ToList();
        }

        // This function is used to get all achievements from the database.
        public async Task<List<Achievement>> GetAchievementAsync()
        {
            await Init();
            return await Database.Table<Achievement>().Where(i => i.Achievement_id != null).ToListAsync();
        }

        // This function is used to add a new achievement to the database.
        public async Task<string> AddAchievementAsync(Achievement achievement)
        {
            await Init();
            await Database.InsertOrReplaceAsync(achievement);
            Console.WriteLine($"Achievement Added: {achievement}");
            return achievement.Achievement_id;
        }

        // This function is used to delete an achievement from the database.
        public async Task<int> DeleteAchievementAsync(Achievement achievement)
        {
            await Init();
            Console.WriteLine($"Achievement Deleted: {achievement}");
            return await Database.DeleteAsync(achievement);
        }

        public async Task<string> AddAchievmentGenre(string achievementId, string genre)
        {
            await Init();
            var achievement = await GetAchievementAsync(achievementId);
            achievement.Achievement_genre = genre;
            await Database.UpdateAsync(achievement);
            return achievement.Achievement_id;
        }

        //public async Task<string> GetAchievmentGenres(string achievementId)
        //{
        //    await Init();
        //    var achievements = await Database.Table<Achievement>().ToListAsync();
        //    return achievements.Where(a => a.Achievement_genre != null && a.Achievement_id == achievementId)
        //}
    }
}
