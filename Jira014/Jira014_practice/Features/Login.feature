Feature: Login to the TMS System
  As a user
  I want to log in to the website
  So that I can access the system securely

  Scenario Outline: Login successfully with valid credentials
    Given the user visits the TMS website
    When the user inputs 'Admin2' and 'Fxu1tw^E'
    And the user clicks on Login button
    Then the user should be redirected to the 'Search Employee' page

  Scenario Outline: Login attempts with different accounts
    Given the user visits the TMS website
    When the user inputs '<username>' and '<password>'
    And the user clicks on Login button
    Then the result should be "<expectedResult>"

  Examples:
    | Scenario               | username | password  | expectedResult                                          |
    | Invalid password       | Admin2   | qp$#tGu^  | The Username or Password you entered is incorrect       |
    | Invalid username       | Admi     | qp$#tGu^E | The Username or Password you entered is incorrect       |
    | Blank username         |          | qp$#tGu^  | This is a required field.                               |
    | Blank password         | Admin2   |           | This is a required field.                               |
    | Blank all fields       |          |           | This is a required field.                               |
