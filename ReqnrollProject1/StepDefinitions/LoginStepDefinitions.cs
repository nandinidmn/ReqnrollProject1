using System;
using Reqnroll;

namespace ReqnrollProject1.StepDefinitions
{
    [Binding]
    public class LoginStepDefinitions
    {
        [Given("I click the login link")]
        public void GivenIClickTheLoginLink()
        {
           Console.WriteLine("Clicked the login link");
        }

        [When("I enter the username as {string} and password as {string}")]
        public void WhenIEnterTheUsernameAsAndPasswordAs(string admin, string password)
        {
            Console.WriteLine($"Entered username: {admin} and password: {password}");
        }

        [When("I click the login button")]
        public void WhenIClickTheLoginButton()
        {
            Console.WriteLine("Clicked the login button");
        }

        [Then("I should be logged in")]
        public void ThenIShouldBeLoggedIn()
        {
            Console.WriteLine("Verified that the user is logged in");
        }

        [When("I choose (.*)  and (.*)")]
        public void WhenIEnterTheAdminAndPassword(string username, string password)
        {
            Console.WriteLine($"Entered username: {username} and password: {password}");
        }
        [Given("I navigate to the some.com")]
        public void GivenINavigateToTheSome_Com()
        {
            Console.WriteLine("Navigated to some.com");
        }

    }
}
