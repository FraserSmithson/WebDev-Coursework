using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebDev_Coursework.Models;

public class Courses
{
    [Key]
    [Column("course_id")]
    public int CourseID {get; set; }

    [Column("course_title")]
    public int CourseTitle {get; set; }
    
    [Column("course_type")]
    public int CourseType {get; set; }

    [Column("course_summary")]
    public int CourseSummary {get; set; }

    [Column("course_award_name")]
    public int CourseAwardName {get; set; }

    [Column("ucas_code")]
    public int UcasCode {get; set; }

    [Column("ucas_points")]
    public int UcasPoints {get; set; }

    [Column("year_of_entry")]
    public int YearOfEntry {get; set; }

    [Column("mode_of_attendance")]
    public int ModeOfAttendance {get; set; }

    [Column("study_length")]
    public int StudyLength {get; set; }

    [Column("has_foundation_year")]
    public int HasFoundationYear {get; set; }

    [Column("course_subject")]
    public int CourseSubject {get; set; }

    [Column("no_longer_recruiting")]
    public int NoLongerRecruiting {get; set; }
}