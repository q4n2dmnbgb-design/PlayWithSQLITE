using SQLite;

namespace PlayWithSQLITE.Models;
using SQLiteNetExtensions.Attributes;

// 💡 שלב 1 (ראו מדריך 01 ותרשים ERD):
// - אילו מרחבי שמות (using directives) דרושים כאן?
// - כיצד מגדירים שמחלקה זו תמופה לטבלה בשם "Courses"?
[Table("Courses")]
public class Course
{
	[PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [NotNull,MaxLength(100)]
    public string Title { get; set; } = string.Empty;

    public int Credits { get; set; } = 3;

    [MaxLength(200)]
    public string Description { get; set; } = string.Empty;
    
    [ForeignKey(typeof(Teacher))]
    public int TeacherId { get; set; }

    [ManyToOne]
    public Teacher? Teacher { get; set; }
    
    [ManyToMany(typeof(Enrollment), CascadeOperations = CascadeOperation.CascadeRead | CascadeOperation.CascadeInsert)]
    public List<Student> Students { get; set; } = [];//[] כמו new List<Student>();

    
    [Ignore]
    public string TeacherName => Teacher?.FullName ?? $"מורה מזהה #{TeacherId}";
}
