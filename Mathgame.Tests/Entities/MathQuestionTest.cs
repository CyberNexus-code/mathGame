
namespace MathGame.Tests.Entities;

public class MathQuestionTest
{
    [Fact]
    public void Addition_ShouldCalculateCorrectAnswer()
    {
        //     Arrange
        //     Set up what the test needs
        var random = new Random();

        // Act
        // Perform the behaviour we're testing

        var question = new MathQuestion(Operation.Addition, random);

        // Assert
        // Verify the result
        Assert.Equal(question.FirstNumber + question.SecondNumber, question.Answer);
    } 
}