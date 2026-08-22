using AgenticInterview.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AgenticInterview.Infrastructure.Persistence.EntityConfigurations;

public class InterviewQuestionConfiguration : IEntityTypeConfiguration<InterviewQuestion>
{
    public void Configure(EntityTypeBuilder<InterviewQuestion> builder)
    {
        builder.HasKey(question => question.Id);

        builder.OwnsOne(question => question.Answer, answerBuilder =>
        {
            answerBuilder.Property(answer => answer.Transcript).HasColumnName("AnswerTranscript");
            answerBuilder.Property(answer => answer.AiFeedback).HasColumnName("AnswerAiFeedback");
            
            answerBuilder.OwnsOne(answer => answer.Score, scoreBuilder =>
            {
                scoreBuilder.Property(score => score.Value).HasColumnName("AnswerScore");
            });
        });
    }
}
