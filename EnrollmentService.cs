public class EnrollmentService { 
    public EnrollmentRecord ProcessRegistration(Student? student, Course? course)
     { 
        if (student is null) 
        throw new ArgumentNullException(nameof(student)); 
        if (course is null) 
        throw new ArgumentNullException(nameof(course)); 
        if (course.EnrolledCount >= course.Capacity) 
        throw new CapacityReachedException(course.Code); 
        string standing = student.GPA switch {
             >= 3.5m => "Honors", 
             >= 2.5m => "Good Standing",
             _ => "Academic Warning" }; 
             Console.WriteLine($" {student.Name} is in {standing}.");
        // TODO 3: Return EnrollmentRecord
        return new EnrollmentRecord(
            student.Id,
            course.Code,
            DateTime.UtcNow
        );
     }
     //The Modular Audit Path (Delegates & Lambdas Not Assessed)
           // TODO 2: Property that holds the delegate listener
   // public delegate void EnrollmentListener(Student student);
    public Action<Student>? Listener { get; set; }

    public void FinalizeEnrollment(Student s)
    {
        Console.WriteLine("Persisting to database...");

        // TODO 3: Invoke the listener if it exists
        Listener?.Invoke(s);
    

    }
     }


