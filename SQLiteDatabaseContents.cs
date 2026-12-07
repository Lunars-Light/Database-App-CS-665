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
        [PrimaryKey, Unique, MaxLength(10)]
        public string id { get; set; }  
        
        public string User_id { get; set; }
        public string Achievement_id { get; set; }
        public float Value_of_achievement { get; set; }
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
            await Database.CreateTableAsync<User>();
            await Database.CreateTableAsync<Achievement>();
            await Database.CreateTableAsync<User_Achievement>();
        }

        // This function is used to get the total count of achievements from a specific user.
        public async Task<int> GetUserAchievementsCount(string userId)
        {
            await Init();
            int count = await Database.Table<User_Achievement>().Where(u => u.User_id == userId).CountAsync();
            if (count > 0)
                return count;
            return 0;
        }

        // This function is used to get all achievments from a specific user from the database.
        public async Task<List<Achievement>> GetAllAchievements(string userId)
        {
            await Init();
            var userAchievements = await Database.Table<User_Achievement>().Where(u => u.User_id == userId).ToListAsync();
            var achievementIds = userAchievements.Select(ua => ua.Achievement_id).ToList();
            return await Database.Table<Achievement>().Where(a => achievementIds.Contains(a.Achievement_id)).ToListAsync();
        }

        // This function is used to get a specific achievement from the database.
        public async Task<Achievement> GetAchievementAsync(string achievementId)
        {
            await Init();
            return await Database.FindAsync<Achievement>(achievementId);
        }

        // This function is used to get a specific UserAchievement from the database uing its ID.
        public async Task<User_Achievement> GetUserAchievementAsync(string id)
        {
            await Init();
            return await Database.FindAsync<User_Achievement>(id);
        }

        // This function is used to get a specific UserAchievement from the database using the User_id and Achievement_id.
        public async Task<User_Achievement> GetUserAchievementAsync(string userId, string AchievementId)
        {
            await Init();
            return await Database.Table<User_Achievement>().Where(u => u.User_id == userId && u.Achievement_id == AchievementId).FirstOrDefaultAsync();
        }

        public async Task<float> GetUserAchievementFrequencyPerDayAsync(string userId)
        {
            await Init();
            var userAchievements = await Database.Table<User_Achievement>().Where(u => u.User_id == userId).ToListAsync();
            return userAchievements.Count / 365.0f;
        }

        //public async Task<List<string>> GetAchievementIDsAsync()
        //{
        //    await Init();
        //    var achievements = await Database.Table<Achievement>().ToListAsync();
        //    return achievements.Select(a => a.Achievement_id).ToList();
        //}

        //public async Task<List<string>> GetAchievementNamesAsync()
        //{
        //    await Init();
        //    var achievements = await Database.Table<Achievement>().ToListAsync();
        //    return achievements.Select(a => a.Achievement_name).ToList();
        //}

        // This function is used to get all achievements from the database.
        public async Task<List<Achievement>> GetAchievementAsync()
        {
            await Init();
            return await Database.Table<Achievement>().Where(i => i.Achievement_id != null).ToListAsync();
        }

        // This function is used to get a specific user and if found to return a boolean value.
        public async Task<bool> FindUserAsync(string userId)
        {
            await Init();
            var user = await Database.Table<User>().Where(u => u.User_id == userId).FirstOrDefaultAsync();
            return user != null;
        }

        // This function is used to add a new user to the database.
        public async Task<string> AddUserAsync(User user)
        {
            await Init();
            await Database.InsertAsync(user);
            return user.User_id;
        }

        // This function is used to add a new Achievement to the database.
        public async Task<string> AddAchievementAsync(Achievement achievement)
        {
            await Init();
            await Database.InsertOrReplaceAsync(achievement);
            Console.WriteLine($"Achievement Added: {achievement}");
            return achievement.Achievement_id;
        }

        // This function is used to add a new UserAchievement to the database/
        public async Task<string> AddUserAchievementAsync(User_Achievement user_achievement)
        {
            await Init();
            await Database.InsertOrReplaceAsync(user_achievement);
            Console.WriteLine($"User Achievement Added: {user_achievement}");
            return user_achievement.id;
        }

        // This function is used to delete an achievement from the database.
        public async Task<int> DeleteAchievementAsync(Achievement achievement)
        {
            await Init();
            Console.WriteLine($"Achievement Deleted: {achievement}");
            return await Database.DeleteAsync(achievement);
        }

        // This function is used to delete a UserAchievment from the database.
        public async Task<int> DeleteUserAchievementAsync(User_Achievement user_achievement)
        {
            await Init();
            Console.WriteLine($"User Achievement Deleted: {user_achievement}");
            return await Database.DeleteAsync(user_achievement);
        }

        // This function is used to add an achievment genre to the Achievment table.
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

        // This function is used to add an achievement value to the UserAchievment table.
        public async Task<float> AddUserAchievementValue(string userAchievementId, float value)
        {
            await Init();
            var userAchievement = await GetUserAchievementAsync(userAchievementId);
            userAchievement.Value_of_achievement = value;
            await Database.UpdateAsync(userAchievement);
            return userAchievement.Value_of_achievement;
        }
    }
}
