Feature: Search Book With Multiple Results
    
    Scenario Outline: Search book with multiple results
     Given there are books named 'Learning JavaScript Design Patterns' and 'Designing Evolvable Web APIs with ASP.NET'
     And the user is on the Book Store page
     When the user inputs book name "<keyword>"
     Then all books displayed should contain the <keyword> in their title

    Examples:
    | keyword |
    | design  |
    | Design  |
