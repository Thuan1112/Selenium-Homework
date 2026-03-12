Feature: Search for Project

Scenario: Search project with specific criteria
  Given the user is logged into the application for search
  And the user opens the Project menu
  And the user clicks on the Search Project option
  When the user enters the project name for search "Project 3"
  And the user selects the location for search "Offshore Vietnam Ho Chi Minh city"
  And the user selects the project type for search "ODC"
  And the user clicks on the Search button
    # Then all matching projects should be displayed