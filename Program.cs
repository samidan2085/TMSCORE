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
{git checkout -b module-1-session-3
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






















