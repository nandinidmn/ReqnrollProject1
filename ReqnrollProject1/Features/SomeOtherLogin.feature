Feature: SomeOtherLogin

     Perform login with Forget password

@forgetpassword
Scenario: Test login with forget password credentials
	Given I click the login link
	And I click the forget password link from the login page
	And I enter the email for forget password
	And I click the send button
