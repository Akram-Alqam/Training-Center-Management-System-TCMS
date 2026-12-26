USE [TCMS]
GO
SET IDENTITY_INSERT [dbo].[Users] ON 
GO
INSERT [dbo].[Users] ([Id], [Name], [Address], [Discriminator], [Username], [Password], [Phone], [Salary]) VALUES (1, N'Samer', N'Hebron', N'Secretary', N'Samer', N'1234cs', NULL, NULL)
GO
INSERT [dbo].[Users] ([Id], [Name], [Address], [Discriminator], [Username], [Password], [Phone], [Salary]) VALUES (2, N'Ali', N'Bethlehem', N'Trainee', NULL, NULL, N'0599999999', NULL)
GO
INSERT [dbo].[Users] ([Id], [Name], [Address], [Discriminator], [Username], [Password], [Phone], [Salary]) VALUES (3, N'Ahmad', N'Hebron', N'Trainer', NULL, NULL, NULL, CAST(3000.00 AS Decimal(18, 2)))
GO
INSERT [dbo].[Users] ([Id], [Name], [Address], [Discriminator], [Username], [Password], [Phone], [Salary]) VALUES (4, N'Samer', N'Ramalah', N'Secretary', N'Akram_Alqam', N'TXT.23100', NULL, NULL)
GO
INSERT [dbo].[Users] ([Id], [Name], [Address], [Discriminator], [Username], [Password], [Phone], [Salary]) VALUES (5, N'Ali', N'Bethlehem', N'Secretary', N'ali_', N'TXT.23100', NULL, NULL)
GO
INSERT [dbo].[Users] ([Id], [Name], [Address], [Discriminator], [Username], [Password], [Phone], [Salary]) VALUES (10, N'Ahmad', N'Nablus', N'Secretary', N'Ahmad17', N'Ahmad_muslim0', NULL, NULL)
GO
INSERT [dbo].[Users] ([Id], [Name], [Address], [Discriminator], [Username], [Password], [Phone], [Salary]) VALUES (11, N'Samer', N'Hello', N'Secretary', N'anthing', N'TXT.22200', NULL, NULL)
GO
INSERT [dbo].[Users] ([Id], [Name], [Address], [Discriminator], [Username], [Password], [Phone], [Salary]) VALUES (12, N'Akram', N'Hebron', N'Secretary', N'akram123', N'File.23100', NULL, NULL)
GO
INSERT [dbo].[Users] ([Id], [Name], [Address], [Discriminator], [Username], [Password], [Phone], [Salary]) VALUES (14, N'Akram', N'Bethlehem', N'Trainer', NULL, NULL, NULL, CAST(5500.00 AS Decimal(18, 2)))
GO
INSERT [dbo].[Users] ([Id], [Name], [Address], [Discriminator], [Username], [Password], [Phone], [Salary]) VALUES (16, N'Akk', N'ssaca', N'Trainer', NULL, NULL, NULL, CAST(999.00 AS Decimal(18, 2)))
GO
INSERT [dbo].[Users] ([Id], [Name], [Address], [Discriminator], [Username], [Password], [Phone], [Salary]) VALUES (20, N'Ezdehar', N'Hebron', N'Trainer', NULL, NULL, NULL, CAST(6500.00 AS Decimal(18, 2)))
GO
INSERT [dbo].[Users] ([Id], [Name], [Address], [Discriminator], [Username], [Password], [Phone], [Salary]) VALUES (21, N'Akram', N'Nablus', N'Trainee', NULL, NULL, N'0599992470', NULL)
GO
INSERT [dbo].[Users] ([Id], [Name], [Address], [Discriminator], [Username], [Password], [Phone], [Salary]) VALUES (22, N'Omar', N'asvabvuoa', N'Trainee', NULL, NULL, N'05999999999', NULL)
GO
INSERT [dbo].[Users] ([Id], [Name], [Address], [Discriminator], [Username], [Password], [Phone], [Salary]) VALUES (23, N'Akram', N'Hebron', N'Trainee', NULL, NULL, N'0599992470', NULL)
GO
INSERT [dbo].[Users] ([Id], [Name], [Address], [Discriminator], [Username], [Password], [Phone], [Salary]) VALUES (24, N'test1', N'Ramalah', N'Secretary', N'test12', N'1234', NULL, NULL)
GO
INSERT [dbo].[Users] ([Id], [Name], [Address], [Discriminator], [Username], [Password], [Phone], [Salary]) VALUES (25, N'T1', N'Hebron', N'Trainer', NULL, NULL, NULL, CAST(2500.00 AS Decimal(18, 2)))
GO
INSERT [dbo].[Users] ([Id], [Name], [Address], [Discriminator], [Username], [Password], [Phone], [Salary]) VALUES (26, N'N1', N'Ramalah', N'Trainee', NULL, NULL, N'0590000000', NULL)
GO
SET IDENTITY_INSERT [dbo].[Users] OFF
GO
SET IDENTITY_INSERT [dbo].[Courses] ON 
GO
INSERT [dbo].[Courses] ([CourseId], [Title], [Description], [Fee], [TrainerId]) VALUES (1, N'Introduction to Programming', N'Learn the Basics of one Programming Language', CAST(500.00 AS Decimal(18, 2)), 3)
GO
INSERT [dbo].[Courses] ([CourseId], [Title], [Description], [Fee], [TrainerId]) VALUES (3, N'DataBases', N'DBMS Course', CAST(3000.00 AS Decimal(18, 2)), 3)
GO
INSERT [dbo].[Courses] ([CourseId], [Title], [Description], [Fee], [TrainerId]) VALUES (4, N'Akram', N'This Course is gretfully for those learners', CAST(2500.00 AS Decimal(18, 2)), 14)
GO
INSERT [dbo].[Courses] ([CourseId], [Title], [Description], [Fee], [TrainerId]) VALUES (7, N'C1', N'Test', CAST(100.00 AS Decimal(18, 2)), 3)
GO
SET IDENTITY_INSERT [dbo].[Courses] OFF
GO
SET IDENTITY_INSERT [dbo].[Registrations] ON 
GO
INSERT [dbo].[Registrations] ([RegistrationId], [RegistrationDate], [Result], [TraineeId], [CourseId]) VALUES (1, CAST(N'2026-12-26T20:46:11.7789091' AS DateTime2), NULL, 2, 3)
GO
INSERT [dbo].[Registrations] ([RegistrationId], [RegistrationDate], [Result], [TraineeId], [CourseId]) VALUES (5, CAST(N'2026-12-26T21:22:15.2620912' AS DateTime2), NULL, 2, 1)
GO
INSERT [dbo].[Registrations] ([RegistrationId], [RegistrationDate], [Result], [TraineeId], [CourseId]) VALUES (6, CAST(N'2026-12-26T22:53:55.2049161' AS DateTime2), NULL, 26, 7)
GO
SET IDENTITY_INSERT [dbo].[Registrations] OFF
GO
SET IDENTITY_INSERT [dbo].[TrainingGroups] ON 
GO
INSERT [dbo].[TrainingGroups] ([TrainingGroupId], [Time], [Room], [CourseId]) VALUES (1, N'Mon 12-3', N'B201', 3)
GO
INSERT [dbo].[TrainingGroups] ([TrainingGroupId], [Time], [Room], [CourseId]) VALUES (2, N'Mon 20-12', N'C225', 1)
GO
INSERT [dbo].[TrainingGroups] ([TrainingGroupId], [Time], [Room], [CourseId]) VALUES (3, N'Mon 12-3', N'B201', 1)
GO
INSERT [dbo].[TrainingGroups] ([TrainingGroupId], [Time], [Room], [CourseId]) VALUES (4, N'12-10', N'R2', 7)
GO
INSERT [dbo].[TrainingGroups] ([TrainingGroupId], [Time], [Room], [CourseId]) VALUES (5, N'2-4', N'R3', 7)
GO
SET IDENTITY_INSERT [dbo].[TrainingGroups] OFF
GO
INSERT [dbo].[TraineeTrainingGroup] ([TraineesId], [TrainingGroupsTrainingGroupId]) VALUES (2, 1)
GO
INSERT [dbo].[TraineeTrainingGroup] ([TraineesId], [TrainingGroupsTrainingGroupId]) VALUES (2, 2)
GO
INSERT [dbo].[TraineeTrainingGroup] ([TraineesId], [TrainingGroupsTrainingGroupId]) VALUES (26, 4)
GO
SET IDENTITY_INSERT [dbo].[Payments] ON 
GO
INSERT [dbo].[Payments] ([PaymentId], [PaymentDate], [Amount], [RegistrationId]) VALUES (1, CAST(N'2026-12-26T22:07:19.6293623' AS DateTime2), CAST(100.00 AS Decimal(18, 2)), 1)
GO
INSERT [dbo].[Payments] ([PaymentId], [PaymentDate], [Amount], [RegistrationId]) VALUES (2, CAST(N'2026-12-26T22:21:38.4774657' AS DateTime2), CAST(2900.00 AS Decimal(18, 2)), 1)
GO
INSERT [dbo].[Payments] ([PaymentId], [PaymentDate], [Amount], [RegistrationId]) VALUES (3, CAST(N'2026-12-26T23:01:55.8936783' AS DateTime2), CAST(40.00 AS Decimal(18, 2)), 6)
GO
INSERT [dbo].[Payments] ([PaymentId], [PaymentDate], [Amount], [RegistrationId]) VALUES (4, CAST(N'2026-12-26T23:02:12.1938271' AS DateTime2), CAST(60.00 AS Decimal(18, 2)), 6)
GO
SET IDENTITY_INSERT [dbo].[Payments] OFF
GO
INSERT [dbo].[__EFMigrationsHistory] ([MigrationId], [ProductVersion]) VALUES (N'20261225011000_InitialCreate', N'10.0.0')
GO
