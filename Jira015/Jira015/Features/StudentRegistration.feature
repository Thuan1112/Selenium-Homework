Feature: Student Registration

  Scenario Outline: Register a student with all fields
    Given the user is on Student Registration Form page
    When the user inputs valid data into all fields
      | FirstName | LastName | Email | Gender | Mobile | Date of Birth | Subject | Hobbies | Picture | Address | State | City |
      |<FirstName>|<LastName>|<Email>|<Gender>|<Mobile>| <DoB>         |<Subject>|<Hobbies>|<Picture>|<Address>|<State>|<City>|
    And the user clicks on Submit button
    Then a successfully message "Thanks for submitting the form" is shown        
    And all information of student form is shown


    Examples:
      | FirstName | LastName | Email                | Gender | Mobile     | DoB         | Subject | Hobbies | Picture        | Address     | State | City   |
      | Jane      | Smith    |thomasnguyen@gmail.com| Male   | 0912345678 | 01 Jan 2000 | Maths   | Reading | Resources\1.jpg| 123 Main St.|  NCR  | Delhi  |
