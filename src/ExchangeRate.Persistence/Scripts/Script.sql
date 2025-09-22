USE [master]
GO
/****** Object:  Database [ExchangeRateDb]    Script Date: 9/22/2025 9:13:14 PM ******/
CREATE DATABASE [ExchangeRateDb]
GO
USE [ExchangeRateDb]
GO
/****** Object:  Table [dbo].[ExchangeRates]    Script Date: 9/22/2025 9:13:14 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ExchangeRates](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[BaseCurrency] [nvarchar](3) NOT NULL,
	[TargetCurrency] [nvarchar](3) NOT NULL,
	[Rate] [decimal](18, 6) NOT NULL,
	[TimestampUtc] [datetime2](7) NOT NULL,
	[Date] [date] NOT NULL,
	[Source] [nvarchar](100) NULL,
	[IsRealTime] [bit] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [dbo].[ExchangeRates] ADD  DEFAULT (CONVERT([date],getutcdate())) FOR [Date]
GO
USE [master]
GO
ALTER DATABASE [ExchangeRateDb] SET  READ_WRITE 
GO
