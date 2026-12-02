IF OBJECT_ID(N'[dbo].[SessionCache]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[SessionCache]
    (
        [Id] nvarchar(449) NOT NULL,
        [Value] varbinary(max) NOT NULL,
        [ExpiresAtTime] datetimeoffset NOT NULL,
        [SlidingExpirationInSeconds] bigint NULL,
        [AbsoluteExpiration] datetimeoffset NULL,
        CONSTRAINT [PK_SessionCache] PRIMARY KEY CLUSTERED ([Id])
    );

    CREATE NONCLUSTERED INDEX [Index_ExpiresAtTime]
        ON [dbo].[SessionCache] ([ExpiresAtTime]);
END;
