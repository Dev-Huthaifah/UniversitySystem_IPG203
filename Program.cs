using UniversitySystem;

var student1 = new Student("S001", "Huthaifah Awadah", "huthaifah@svuonline.org", 88.5);
var student2 = new Student("S002", "Hamza Al-Fares", "hamza@svuonline.org", 92.0);
var prof1 = new Professor("P001", "Dr. Hwaida Al-daood", "hwaida@svuonline.org", "Programming", 12);
var prof2 = new Professor("P002", "Dr. Alaa Al-Ghashi", "alaa@svuonline.org", "Mathematics", 8);
var staff1 = new Staff("T001", "Omar Hasan", "omar@svuonline.org", "IT Support", "Building A, Room 3");

student1.AddCourse("OOP");
student1.AddCourse("Data Structures");
student2.AddCourse("OOP");
student2.AddCourse("Algorithms");

Console.WriteLine("--- Validator (Static Class) ---");
Console.WriteLine($"IsValidEmail('user@svuonline.org'): {Validator.IsValidEmail("user@svuonline.org")}");
Console.WriteLine($"IsValidEmail('not-an-email'): {Validator.IsValidEmail("not-an-email")}");
Console.WriteLine($"IsValidGrade(95.5): {Validator.IsValidGrade(95.5)}");
Console.WriteLine($"IsValidGrade(110): {Validator.IsValidGrade(110)}");

Console.WriteLine("\n--- Encapsulation Demo ---");
Console.WriteLine($"student1.Id (read-only): {student1.Id}");
student1.Email = "bad-email";
Console.WriteLine($"After setting invalid email, email stays: {student1.Email}");

Console.WriteLine("\n--- Polymorphism ---");
var university = new University("Syrian Virtual University");
university.AddMember(student1);
university.AddMember(student2);
university.AddMember(prof1);
university.AddMember(prof2);
university.AddMember(staff1);
university.DisplayAllMembers();

Console.WriteLine("\n--- Delegates and Events ---");
var enrollmentService = new EnrollmentService();
enrollmentService.OnStudentEnrolled += (studentName, courseName) =>
    Console.WriteLine($"Event fired: {studentName} enrolled in {courseName}");
enrollmentService.OnStudentEnrolled += (studentName, courseName) =>
    Console.WriteLine("Audit log updated.");

enrollmentService.Enroll(student1, "Advanced OOP");
enrollmentService.Enroll(student2, "Linear Algebra");
enrollmentService.PrintLog();

Console.WriteLine("\n--- Static Property ---");
Console.WriteLine($"TotalMembers: {AbstractMember.TotalMembers}");

Console.WriteLine("\n--- Filtered View: Professors ---");
var professors = university.GetMembersOfType<Professor>();
foreach (var p in professors)
    p.DisplayDetails();
