// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Data.Models.Foundations.DataFeedLogs;
using RctDataFeed10.Data.Models.Foundations.DataFeedLogs.Exceptions;

namespace RctDataFeed10.Data.Services.Foundations.DataFeedLogs;

public partial class DataFeedLogService
{
    static async ValueTask ValidateDataFeedLogOnAddAsync(DataFeedLog dataFeedLog)
    {
        ValidateDataFeedLogIsNotNull(dataFeedLog);

        Validate(
        (Rule: await IsInvalidAsync(dataFeedLog.Id), Parameter: nameof(DataFeedLog.Id)),
    (Rule: await IsInvalidAsync(dataFeedLog.UserId), Parameter: nameof(DataFeedLog.UserId)),
    (Rule: await IsInvalidAsync(dataFeedLog.DateCreated), Parameter: nameof(DataFeedLog.DateCreated)),
    (Rule: await IsInvalidAsync(dataFeedLog.Output), Parameter: nameof(DataFeedLog.Output)),
    (Rule: await IsInvalidAsync(dataFeedLog.Action), Parameter: nameof(DataFeedLog.Action)),
    (Rule: await IsInvalidLengthAsync(dataFeedLog.Output, 50), Parameter: nameof(DataFeedLog.Output)),
    (Rule: await IsInvalidLengthAsync(dataFeedLog.Action, 50), Parameter: nameof(DataFeedLog.Action))
        );
    }

    static async ValueTask ValidateDataFeedLogOnModifyAsync(DataFeedLog dataFeedLog)
    {
        ValidateDataFeedLogIsNotNull(dataFeedLog);

        Validate(
        (Rule: await IsInvalidAsync(dataFeedLog.Id), Parameter: nameof(DataFeedLog.Id)),
    (Rule: await IsInvalidAsync(dataFeedLog.UserId), Parameter: nameof(DataFeedLog.UserId)),
    (Rule: await IsInvalidAsync(dataFeedLog.DateCreated), Parameter: nameof(DataFeedLog.DateCreated)),
    (Rule: await IsInvalidAsync(dataFeedLog.Output), Parameter: nameof(DataFeedLog.Output)),
    (Rule: await IsInvalidAsync(dataFeedLog.Action), Parameter: nameof(DataFeedLog.Action)),
    (Rule: await IsInvalidLengthAsync(dataFeedLog.Output, 50), Parameter: nameof(DataFeedLog.Output)),
    (Rule: await IsInvalidLengthAsync(dataFeedLog.Action, 50), Parameter: nameof(DataFeedLog.Action))
        );
    }

    private static ValueTask<dynamic> IsInvalidAsync(Guid id) => new(new
    {
        Condition = id == Guid.Empty,
        Message = "Guid is invalid"
    });

    private static ValueTask<dynamic> IsInvalidAsync(int id) => new(new
    {
        Condition = id == 0,
        Message = "Integer is invalid"
    });

    private static ValueTask<dynamic> IsInvalidAsync(decimal value) => new(new
    {
        Condition = !decimal.TryParse(value.ToString(), out _),
        Message = "Decimal value is invalid"
    });

    private static ValueTask<dynamic> IsInvalidAsync(string name) =>
       new ValueTask<dynamic>(new
       {
           Condition = String.IsNullOrWhiteSpace(name),
           Message = "Text is required"
       });

    private static ValueTask<dynamic> IsInvalidAsync(DateTimeOffset date) => new(new
    {
        Condition = date == default,
        Message = "Date is invalid"
    });

    private static ValueTask<dynamic> IsInvalidAsync(DateOnly date) => new(new
    {
        Condition = date == default,
        Message = "Date Only is invalid"
    });

    private static async ValueTask<dynamic> IsInvalidLengthAsync(string text, int maxLength) => new
    {
        Condition = await IsExceedingLengthAsync(text, maxLength),
        Message = $"DataFeedLogName exceed max length of {maxLength} characters"
    };

    private static ValueTask<bool> IsExceedingLengthAsync(string text, int maxLength) =>
        new ValueTask<bool>((text ?? string.Empty).Length > maxLength);

    private static async ValueTask<dynamic> IsInvalidUrlAsync(string url) => new
    {
        Condition = await IsValidUrlAsync(url) is false,
        Message = "Url is invalid"
    };

    private static ValueTask<dynamic> IsNotSameAsync(
        string first,
        string second,
        string secondName) => new ValueTask<dynamic>(new
        {
            Condition = first != second,
            Message = $"Text is not the same as {secondName}"
        });

    public static ValueTask<bool> IsValidUrlAsync(string url)
    {
        if (string.IsNullOrWhiteSpace(url))
        {
            return new ValueTask<bool>(false);
        }

        if (!Uri.TryCreate(url, UriKind.Absolute, out Uri? uriResult))
        {
            return new ValueTask<bool>(false);
        }

        return new ValueTask<bool>(uriResult.Scheme == Uri.UriSchemeHttp || uriResult.Scheme == Uri.UriSchemeHttps);
    }

    private static async ValueTask ValidateIdAsync(Guid id) =>
        Validate((Rule: await IsInvalidAsync(id), Parameter: nameof(DataFeedLog.Id)));

    private static void ValidateDataFeedLogIsNotNull(DataFeedLog dataFeedLog)
    {
        if (dataFeedLog is null)
        {
            throw new NullDataFeedLogException(message: "DataFeedLog is null");
        }
    }

    private static ValueTask ValidateStorageDataFeedLogAsync(DataFeedLog maybeDataFeedLog, Guid id)
    {
        if (maybeDataFeedLog is null)
        {
            throw new NotFoundDataFeedLogException(
                message: $"DataFeedLog not found with Id: {id}");
        }

        return ValueTask.CompletedTask;
    }

    private static async ValueTask ValidateAgainstStorageDataFeedLogOnModifyAsync(
        DataFeedLog inputDataFeedLog, DataFeedLog storageDataFeedLog)
    {
        Validate(
            (Rule: await IsNotSameAsync(
                first: inputDataFeedLog.Output.ToString(),
                second: storageDataFeedLog.Output.ToString(),
                secondName: nameof(DataFeedLog.Output)),

            Parameter: nameof(DataFeedLog.Output)));
    }

    private static void Validate(params (dynamic Rule, string Parameter)[] validations)
    {
        var invalidDataFeedLogException = new InvalidDataFeedLogException(
            message: "DataFeedLog is invalid, fix the errors and try again.");

        foreach ((dynamic rule, string parameter) in validations)
        {
            if (rule.Condition)
            {
                invalidDataFeedLogException.UpsertDataList(
                    key: parameter,
                    value: rule.Message);
            }
        }

        invalidDataFeedLogException.ThrowIfContainsErrors();
    }
}

