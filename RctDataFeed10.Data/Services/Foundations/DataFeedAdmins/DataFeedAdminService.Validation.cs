// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using RctDataFeed10.Data.Models.Foundations.DataFeedAdmins;
using RctDataFeed10.Data.Models.Foundations.DataFeedAdmins.Exceptions;

namespace RctDataFeed10.Data.Services.Foundations.DataFeedAdmins;

public partial class DataFeedAdminService
{
    static async ValueTask ValidateDataFeedAdminOnAddAsync(DataFeedAdmin dataFeedAdmin)
    {
        ValidateDataFeedAdminIsNotNull(dataFeedAdmin);

        Validate(
        (Rule: await IsInvalidAsync(dataFeedAdmin.Id), Parameter: nameof(DataFeedAdmin.Id)),
    (Rule: await IsInvalidAsync(dataFeedAdmin.AdminUser), Parameter: nameof(DataFeedAdmin.AdminUser)),
    (Rule: await IsInvalidLengthAsync(dataFeedAdmin.AdminUser, 96), Parameter: nameof(DataFeedAdmin.AdminUser))
        );
    }

    static async ValueTask ValidateDataFeedAdminOnModifyAsync(DataFeedAdmin dataFeedAdmin)
    {
        ValidateDataFeedAdminIsNotNull(dataFeedAdmin);

        Validate(
        (Rule: await IsInvalidAsync(dataFeedAdmin.Id), Parameter: nameof(DataFeedAdmin.Id)),
    (Rule: await IsInvalidAsync(dataFeedAdmin.AdminUser), Parameter: nameof(DataFeedAdmin.AdminUser)),
    (Rule: await IsInvalidLengthAsync(dataFeedAdmin.AdminUser, 96), Parameter: nameof(DataFeedAdmin.AdminUser))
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
        Message = $"DataFeedAdminName exceed max length of {maxLength} characters"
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
        Validate((Rule: await IsInvalidAsync(id), Parameter: nameof(DataFeedAdmin.Id)));

    private static void ValidateDataFeedAdminIsNotNull(DataFeedAdmin dataFeedAdmin)
    {
        if (dataFeedAdmin is null)
        {
            throw new NullDataFeedAdminException(message: "DataFeedAdmin is null");
        }
    }

    private static ValueTask ValidateStorageDataFeedAdminAsync(DataFeedAdmin maybeDataFeedAdmin, Guid id)
    {
        if (maybeDataFeedAdmin is null)
        {
            throw new NotFoundDataFeedAdminException(
                message: $"DataFeedAdmin not found with Id: {id}");
        }

        return ValueTask.CompletedTask;
    }

    private static async ValueTask ValidateAgainstStorageDataFeedAdminOnModifyAsync(
        DataFeedAdmin inputDataFeedAdmin, DataFeedAdmin storageDataFeedAdmin)
    {
        Validate(
            (Rule: await IsNotSameAsync(
                first: inputDataFeedAdmin.AdminUser.ToString(),
                second: storageDataFeedAdmin.AdminUser.ToString(),
                secondName: nameof(DataFeedAdmin.AdminUser)),

            Parameter: nameof(DataFeedAdmin.AdminUser)));
    }

    private static void Validate(params (dynamic Rule, string Parameter)[] validations)
    {
        var invalidDataFeedAdminException = new InvalidDataFeedAdminException(
            message: "DataFeedAdmin is invalid, fix the errors and try again.");

        foreach ((dynamic rule, string parameter) in validations)
        {
            if (rule.Condition)
            {
                invalidDataFeedAdminException.UpsertDataList(
                    key: parameter,
                    value: rule.Message);
            }
        }

        invalidDataFeedAdminException.ThrowIfContainsErrors();
    }
}

