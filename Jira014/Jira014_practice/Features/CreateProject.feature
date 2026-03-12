Feature: Create Project

  Scenario: Create a new project with all required fields successfully
  Given the user is logged into the application for project creation
  And the user open the Project menu to click on Create Project option
  And the user clicks on Create Project option
  And the user enters the project name "TMS Automation Tool"
  And the user selects the project type "ODC"
  And the user selects the project status "Pending"
  And the user enters the start date "06-Jan-2020"
  And the user enters the end date "07-Dec-2024"
  And the user enters the size in days "60"
  And the user selects the location "Offshore Vietnam Ho Chi Minh city"
  And the user selects the project manager "Duc Le (20)"
  And the user selects the delivery manager "Manh Le (25)"
  And the user selects the engagement manager "Manh Le (25)"
  And the user enters the short description "Automation test tool development"
  And the user enters the long description "This project includes creating UI and API automation test"
  And the user enters the technologies "Selenium, .NET, SQL"
  And the user enters the client name "ABC Corporation"
  And the user selects the client industry "Technology"
  And the user enters the client description "A top-tier software outsourcing partner"
  When the user clicks on Create button

    # Then the project should be created successfully and appear in the list
