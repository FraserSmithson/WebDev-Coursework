using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebDev_Coursework.Models;

[Table("Course_Information")]
public class Courses
{
    [Key]
    [Column("CourseID")]
    public int CourseID {get; set; }

    [Column("CourseTitle")]
    public string CourseTitle {get; set; } = string.Empty;
    
    [Column("CourseType")]
    public string CourseType {get; set; } = string.Empty;

    [Column("CourseSummary")]
    public string CourseSummary {get; set; } = string.Empty;

    [Column("CourseAwardName")]
    public string CourseAwardName {get; set; } = string.Empty;

    [Column("UcasCode")]
    public string? UcasCode {get; set; } = string.Empty;

    [Column("UcasPoints")]
    public int? UcasPoints {get; set; }

    [Column("YearOfEntry")]
    public int YearOfEntry {get; set; }

    [Column("ModeOfAttendance")]
    public string ModeOfAttendance {get; set; } = string.Empty;

    [Column("StudyLength")]
    public int StudyLength {get; set; }

    [Column("HasFoundationYear")]
    public string HasFoundationYear {get; set; } = string.Empty;

    [Column("CourseSubject")]
    public string CourseSubject {get; set; } = string.Empty;

    [Column("NoLongerRecruiting")]
    public string NoLongerRecruiting {get; set; } = string.Empty;
}