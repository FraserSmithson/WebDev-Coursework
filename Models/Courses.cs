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
    public int CourseTitle {get; set; }
    
    [Column("CourseType")]
    public int CourseType {get; set; }

    [Column("CourseSummary")]
    public int CourseSummary {get; set; }

    [Column("CourseAwardName")]
    public int CourseAwardName {get; set; }

    [Column("UcasCode")]
    public int? UcasCode {get; set; }

    [Column("UcasPoints")]
    public int? UcasPoints {get; set; }

    [Column("YearOfEntry")]
    public int YearOfEntry {get; set; }

    [Column("ModeOfAttendance")]
    public int ModeOfAttendance {get; set; }

    [Column("StudyLength")]
    public int StudyLength {get; set; }

    [Column("HasFoundationYear")]
    public int HasFoundationYear {get; set; }

    [Column("CourseSubject")]
    public int CourseSubject {get; set; }

    [Column("NoLongerRecruiting")]
    public int NoLongerRecruiting {get; set; }
}