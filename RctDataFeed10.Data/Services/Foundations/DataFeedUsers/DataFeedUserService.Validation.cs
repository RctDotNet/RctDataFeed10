// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Data.Models.Foundations.DataFeedUsers;
using RctDataFeed10.Data.Models.Foundations.DataFeedUsers.Exceptions;

namespace RctDataFeed10.Data.Services.Foundations.DataFeedUsers;

public partial class DataFeedUserService
{
    static async ValueTask ValidateDataFeedUserOnAddAsync(DataFeedUser dataFeedUser)
    {
        ValidateDataFeedUserIsNotNull(dataFeedUser);

        Validate(
        (Rule: await IsInvalidAsync(dataFeedUser.Id), Parameter: nameof(DataFeedUser.Id)),
    (Rule: await IsInvalidAsync(dataFeedUser.Displayname), Parameter: nameof(DataFeedUser.Displayname)),
    (Rule: await IsInvalidAsync(dataFeedUser.Email), Parameter: nameof(DataFeedUser.Email)),
    (Rule: await IsInvalidAsync(dataFeedUser.UserId), Parameter: nameof(DataFeedUser.UserId)),
    (Rule: await IsInvalidAsync(dataFeedUser.Role), Parameter: nameof(DataFeedUser.Role)),
    (Rule: await IsInvalidLengthAsync(dataFeedUser.Displayname, 128), Parameter: nameof(DataFeedUser.Displayname)),
    (Rule: await IsInvalidLengthAsync(dataFeedUser.Email, 128), Parameter: nameof(DataFeedUser.Email)),
    (Rule: await IsInvalidLengthAsync(dataFeedUser.Role, 50), Parameter: nameof(DataFeedUser.Role))
        );
    }

    static async ValueTask ValidateDataFeedUserOnModifyAsync(DataFeedUser dataFeedUser)
    {
        ValidateDataFeedUserIsNotNull(dataFeedUser);

        Validate(
        (Rule: await IsInvalidAsync(dataFeedUser.Id), Parameter: nameof(DataFeedUser.Id)),
    (Rule: await IsInvalidAsync(dataFeedUser.Displayname), Parameter: nameof(DataFeedUser.Displayname)),
    (Rule: await IsInvalidAsync(dataFeedUser.Email), Parameter: nameof(DataFeedUser.Email)),
    (Rule: await IsInvalidAsync(dataFeedUser.UserId), Parameter: nameof(DataFeedUser.UserId)),
    (Rule: await IsInvalidAsync(dataFeedUser.Role), Parameter: nameof(DataFeedUser.Role)),
    (Rule: await IsInvalidLengthAsync(dataFeedUser.Displayname, 128), Parameter: nameof(DataFeedUser.Displayname)),
    (Rule: await IsInvalidLengthAsync(dataFeedUser.Email, 128), Parameter: nameof(DataFeedUser.Email)),
    (Rule: await IsInvalidLengthAsync(dataFeedUser.Role, 50), Parameter: nameof(DataFeedUser.Role))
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
        Message = $"DataFeedUserName exceed max length of {maxLength} characters"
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
        Validate((Rule: await IsInvalidAsync(id), Parameter: nameof(DataFeedUser.Id)));

    private static void ValidateDataFeedUserIsNotNull(DataFeedUser dataFeedUser)
    {
        if (dataFeedUser is null)
        {
            throw new NullDataFeedUserException(message: "DataFeedUser is null");
        }
    }

    private static ValueTask ValidateStorageDataFeedUserAsync(DataFeedUser maybeDataFeedUser, Guid id)
    {
        if (maybeDataFeedUser is null)
        {
            throw new NotFoundDataFeedUserException(
                message: $"DataFeedUser not found with Id: {id}");
        }

        return ValueTask.CompletedTask;
    }

    private static async ValueTask ValidateAgainstStorageDataFeedUserOnModifyAsync(
        DataFeedUser inputDataFeedUser, DataFeedUser storageDataFeedUser)
    {
        Validate(
            (Rule: await IsNotSameAsync(
                first: inputDataFeedUser.Displayname.ToString(),
                second: storageDataFeedUser.Displayname.ToString(),
                secondName: nameof(DataFeedUser.Displayname)),

            Parameter: nameof(DataFeedUser.Displayname)));
    }

    private static void Validate(params (dynamic Rule, string Parameter)[] validations)
    {
        var invalidDataFeedUserException = new InvalidDataFeedUserException(
            message: "DataFeedUser is invalid, fix the errors and try again.");

        foreach ((dynamic rule, string parameter) in validations)
        {
            if (rule.Condition)
            {
                invalidDataFeedUserException.UpsertDataList(
                    key: parameter,
                    value: rule.Message);
            }
        }

        invalidDataFeedUserException.ThrowIfContainsErrors();
    }
}

