Feature: Login

   Testing the login deature of application

Background: 
	Given I click the login link
Rule: 
    This scenario below are specific for the MVP release
	Background: 
	Given I navigate to the some.com
@login
Scenario: Test login with valid credentials
	When I enter the username as "admin" and password as "password"
	And I click the login button
	Then I should be logged in 


	@login
Scenario: Test login with invalid credentials
	When I enter the username as "admin" and password as "invalidpassword"
	And I click the login button
	Then I should be logged in 



	Rule: 
    This scenario below are specific for the Prod release
	@login
Scenario Outline: Test login with multiple credentials
	When I choose <username>  and <password>
	And I click the login button
	Then I should be logged in 

	Examples: 
	| username | password |
	| admin    | password |
	| user1    | pass1    |
	| user2    | pass2    |