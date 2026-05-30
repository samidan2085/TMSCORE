/*Environment,
primitives &
null safety*
TmsCore_Session1*/
Console.WriteLine("Hello, Sample World!");
/*string region = null; // ⚠️ Compiler warning CS8600
Console.WriteLine(region.ToUpper()); 
*/
string? region = null;
// Null-conditional operator '?.' — skip the call if null
// If region is null, ToUpper() never executes. No crash.

string? upperRegion = region?.ToUpper();
Console.WriteLine($"Region (conditional): {upperRegion}");
var enrollment = new EnrollmentRecord("STU-001", "CS-401", DateTime.UtcNow);
Console.WriteLine(enrollment);
// Null-coalescing operator '??' — provide a fallback value
// If region is null, use "Unassigned" instead.
string displayRegion = region ?? "Unassigned";
Console.WriteLine($"Region (coalesced): {displayRegion}");
region ??= "Addis Ababa";
Console.WriteLine($"Region (assigned): {region}");
string studentName = "Abeba";
string studentId = "STU-001";
int enrollmentCount = 3;
decimal grantAmount = 1999.99m; // 'm' suffix marks a decimal literal
DateTime enrolledAt = DateTime.UtcNow;
string? campusRegion = null;
Console.WriteLine($"Student: {studentName} ({studentId})");
Console.WriteLine($"Courses: {enrollmentCount}");
Console.WriteLine($"Grant: {grantAmount:F2}");
Console.WriteLine($"Enrolled: {enrolledAt:yyyy-MM-dd}");
Console.WriteLine($"Campus: {campusRegion ?? "Not assigned"}");
//Exercise 2: The Ministry Audit Failure (LO 1.2: Primitives)
// Legacy implementation — the bug that caused the audit failure
double grantPerStudent = 1999.99;
double totalAllocation = grantPerStudent * 100_000;
Console.WriteLine($"Total allocated (double): {totalAllocation}");
//Step 2 — Fix It
//Replace the calculation with the decimal type:
// Fixed implementation — exact financial math
decimal grantPerStudent1 = 1999.99m;
decimal totalAllocation1 = grantPerStudent1 * 100_000m;
Console.WriteLine($"Total allocated (decimal): {totalAllocation1}");
Console.WriteLine($"Total allocated (formatted): {totalAllocation1:F2}");

var corrected = enrollment with { CourseCode = "CS-402" };
Console.WriteLine(corrected);
var duplicate = new EnrollmentRecord("STU-001", "CS-401", enrollment.EnrolledAt);
Console.WriteLine($"Same data? {enrollment == duplicate}");
var course = new Course { Code = "CS-401", Title = "Advanced C#", Capacity = 30 };
Console.WriteLine($"Course: {course.Title} (Capacity: {course.Capacity})");
try
{
course.Capacity = -5;
}
catch (ArgumentOutOfRangeException ex)
{
Console.WriteLine($"Caught: {ex.Message}");
}
// Invalid title — should throw
try
{
course.Title = "";
}
catch (ArgumentException ex)
{
Console.WriteLine($"Caught: {ex.Message}");
}
var s = new Student { Id = "S1", Name = "Abeba", Age = 20, GPA = 3.8m };
Console.WriteLine($"Student: {s.Name}, GPA: {s.GPA}");
var s1 = new Student { Id = "S2", Name = "samuel", Age = 24, GPA = 3.57m };
Console.WriteLine($"Student: {s1.Name}, GPA: {s1.GPA}");
var s2 = new Student { Id = "S2", Name = "sosina", Age = 25, GPA = 3.5m };
Console.WriteLine($"Student: {s.Name}, GPA: {s.GPA}");
var s3 = new Student { Id = "S3", Name = "Epheram", Age = 30, GPA = 3.7m };
Console.WriteLine($"Student: {s.Name}, GPA: {s.GPA}");
void PrintGradeReport(IEnumerable<IGradable> assessments)   

{
Console.WriteLine("--- Grade Report ---");
foreach (var item in assessments)
{
Console.WriteLine($"{item.Title}: {item.CalculateGrade():F2}%");
}
}
// Test it — one array holds two completely different types
IGradable[] cohortAssessments = [
new Quiz { Title = "C# Basics", CorrectAnswers = 18, TotalQuestions = 20 },
new LabAssignment { Title = "Registration API", FunctionalityScore = 90m, CodeQualityScore = 85m }
];
PrintGradeReport(cohortAssessments);
var service = new EnrollmentService(); 
// Test 1: Valid registration 
var validStudent = new Student { Id = "S1", Name = "Abeba", Age = 20, GPA = 3.8m }; 
var validCourse = new Course { Code = "CS-401", Title = "Advanced C#", Capacity = 30 }; 
var result = service.ProcessRegistration(validStudent, validCourse); 
Console.WriteLine($"Enrolled: {result.StudentId} in {result.CourseCode}"); 
// Test 2: Null student should throw 
try { service.ProcessRegistration(null, validCourse); } 
catch (ArgumentNullException ex) 
{ Console.WriteLine($"Guard caught: {ex.ParamName}");
} 
// Test 3: Full course should throw 
var fullCourse = new Course { Code = "CS-402", Title = "Full Course", Capacity = 1 
}; 
fullCourse.EnrolledCount = 1; 
try { service.ProcessRegistration(validStudent, fullCourse); } 
catch (InvalidOperationException ex) 
{ Console.WriteLine($"Business rule: {ex.Message}"); }
List<Student> students = [ 
    new Student { Id = "S1", Name = "Abeba", Age = 22, GPA = 3.8m }, 
    new Student { Id = "S2", Name = "Kidane", Age = 21, GPA = 2.4m },
  new Student { Id = "S3", Name = "Dawit", Age = 20, GPA = 3.1m }, 
  new Student { Id = "S4", Name = "Sara", Age = 23, GPA = 3.9m }, 
  new Student { Id = "S5", Name = "Frehiwot", Age = 19, GPA = 2.0m }, 
  new Student { Id = "S6", Name = "Yonas", Age = 24, GPA = 3.5m },
   new Student { Id = "S7", Name = "Meron", Age = 22, GPA = 1.8m }, 
   new Student { Id = "S8", Name = "Tesfaye", Age = 21, GPA = 2.9m } 
   ];
var leaderboard = students
    .Where(s => s.GPA >= 3.5m)      // TODO 1
    .OrderByDescending(s => s.GPA)  // TODO 2
    .Select(s => s.Name)            // TODO 3
    .ToList();                      // TODO 4

Console.WriteLine($"Found {leaderboard.Count} Honors Students:");

foreach (var name in leaderboard)
{
    Console.WriteLine($"- {name}");
}
//Class Average GPA
decimal averageGpa = students.Average(s => s.GPA);

Console.WriteLine($"\nClass Average GPA: {averageGpa:F2}");
//Group by Academic Standing
var standingGroups = students.GroupBy(s => s.GPA switch
{
    >= 3.5m => "Honors",
    >= 2.5m => "Good Standing",
    >= 2.0m => "Probation",
    _ => "Academic Warning"
});

Console.WriteLine("\n--- Academic Standing Report ---");

foreach (var group in standingGroups)
{
    Console.WriteLine($"\n{group.Key} ({group.Count()}):");

    foreach (var ss in group)
    {
        Console.WriteLine($" {ss.Name} GPA: {s.GPA}");
    }
}
//use the C# 12 collection expression with the spread operator
string[] backendCourses = ["C#", "ASP.NET Core"];
string[] frontendCourses = ["TypeScript", "Angular"];

string[] allCourses =
[
    ..backendCourses,
    ..frontendCourses,
    "SQL"
];

Console.WriteLine($"\nFull curriculum: {string.Join(", ", allCourses)}");




















