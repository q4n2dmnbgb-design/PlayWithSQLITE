using System.Collections.ObjectModel;
using System.Windows.Input;
using PlayWithSQLITE.Models.DTOs;
using PlayWithSQLITE.Services;

namespace PlayWithSQLITE.ViewModels;

/// <summary>
/// ViewModel למסך הדוחות והשאילתות המתקדמות (ReportsPage).
/// האוספים ו-StatusMessage מוכנים ומחוברים ל-XAML.
/// משימתכם בשלב 5 (ראו מדריך 05): יצירת הפקודות (ICommand) והפעלת שאילתות הדוחות מ-IDatabaseService!
/// </summary>
public class ReportsViewModel : BaseViewModel
{
    private readonly IDatabaseService _databaseService;
    private string _statusMessage = string.Empty;

    public ObservableCollection<CourseGradeSummary> CourseSummaries { get; } = new();
    public ObservableCollection<GradeLevelCount> GradeDistributions { get; } = new();

    public string StatusMessage
    {
        get => _statusMessage;
        set
        {
            if (_statusMessage == value) return;
            _statusMessage = value;
            OnPropertyChanged();
        }
    }

    // 💡 שלב 5: שלוש הפקודות המקושרות לכפתורים ב-ReportsPage.xaml
    public ICommand? LoadReportsCommand { get; }
    public ICommand? SeedDataCommand { get; }
    public ICommand? ClearDataCommand { get; }

    public ReportsViewModel(IDatabaseService databaseService)
    {
        _databaseService = databaseService;
        Title = "דוחות ושאילתות מתקדמות (JOIN & GROUP BY)";

        LoadReportsCommand = new Command(async () => await LoadReportsAsync());
        SeedDataCommand = new Command(async () => await SeedDataAsync());
        ClearDataCommand = new Command(async () => await ClearDataAsync());
    }

    public async Task LoadReportsAsync()
    {if (IsLoading) return;
        try
        {
            IsLoading = true;
            StatusMessage = "טוען דוחות...";

            var summaries = await _databaseService.GetCourseGradeSummariesAsync();
            CourseSummaries.Clear();
            foreach (var s in summaries)
            {
                CourseSummaries.Add(s);
            }

            var distributions = await _databaseService.GetStudentDistributionByGradeLevelAsync();
            GradeDistributions.Clear();
            foreach (var d in distributions)
            {
                GradeDistributions.Add(d);
            }

            StatusMessage = $"נטענו {CourseSummaries.Count} דוחות קורסים ו-{GradeDistributions.Count} שכבות גיל.";
        }
        catch (Exception ex)
        {
            StatusMessage = $"שגיאה בטעינת הדוחות: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    private async Task SeedDataAsync()
    {if (IsLoading) return;
        try
        {
            IsLoading = true;
            StatusMessage = "זורע נתוני הדגמה...";
            await _databaseService.SeedSampleDataAsync();
        }
        finally
        {
            IsLoading = false;
        }

        await LoadReportsAsync();
    }

    private async Task ClearDataAsync()
    {if (IsLoading) return;
        try
        {
            IsLoading = true;
            await _databaseService.ClearAllDataAsync();
            CourseSummaries.Clear();
            GradeDistributions.Clear();
            StatusMessage = "המסד רוקן בהצלחה.";
        }
        finally
        {
            IsLoading = false;
        }
    }
}
