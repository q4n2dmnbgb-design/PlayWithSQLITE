using SQLite;
namespace PlayWithSQLITE;


/// <summary>
/// מחלקה סטטית לריכוז קבועי ההגדרה של מסד הנתונים (מיקום הקובץ והרשאות הפתיחה).
/// ראו מדריך 02: מחלקת Constants, הבנת IDatabaseService ומימוש CRUD.
/// </summary>
public static class Constants
{
    public const string DatabaseFilename = "SchoolLms.db3";
    public const SQLiteOpenFlags Flags =SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.Create | SQLiteOpenFlags.SharedCache;
    public static string DataBasePath=Path.Combine(FileSystem.AppDataDirectory, DatabaseFilename);
}
