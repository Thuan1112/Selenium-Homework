Feature: Delete book

Scenario Outline: Delete book successfully
    
      Given there is a book named "Git Pocket Guide"    
      And the user logs into the application and redirects to the Profile page 
      When the user searches for the book "Git Pocket Guide"
      And the user clicks on the Delete icon
      And the user clicks on the OK button  
      And the user clicks the OK button of the alert, “Book deleted.”   
      And the book is not shown
