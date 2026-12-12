# Índice dos arquivos e métodos de teste

[Catálogo](README.md) · [Como executar e interpretar testes](../arquivos-de-apoio.md).

Os nomes dos cenários descrevem a regra esperada. Métodos de fixture/handler e fábricas preparam dependências; não são todos testes independentes. As entradas apontam às assinaturas exatas, incluindo auxiliares.

Revisão: 12/12/2026. 86 arquivos de teste.

## tests/Finance.Android.Tests/AberturaInstrumentation.cs

[Abrir arquivo](../../tests/Finance.Android.Tests/AberturaInstrumentation.cs)

### AberturaInstrumentation

- [OnCreate](../../tests/Finance.Android.Tests/AberturaInstrumentation.cs#L12): `void OnCreate(Bundle? arguments)`.
- [OnStart](../../tests/Finance.Android.Tests/AberturaInstrumentation.cs#L18): `void OnStart()`.

## tests/Finance.Api.Tests/Assistant/ApiContractTests.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/Assistant/ApiContractTests.cs)

### ApiContractTests

- [ResponsesKeepTheFieldsTheAppReads](../../tests/Finance.Api.Tests/Assistant/ApiContractTests.cs#L30): `Task ResponsesKeepTheFieldsTheAppReads()`.
- [WalkCaptureAndReviewAsync](../../tests/Finance.Api.Tests/Assistant/ApiContractTests.cs#L52): `Task WalkCaptureAndReviewAsync(HttpClient ana)`.
- [WalkOpenFinanceAsync](../../tests/Finance.Api.Tests/Assistant/ApiContractTests.cs#L75): `Task WalkOpenFinanceAsync(HttpClient ana, PluggyFake pluggy, Guid personId)`.
- [WalkHistoryAsync](../../tests/Finance.Api.Tests/Assistant/ApiContractTests.cs#L112): `Task WalkHistoryAsync(HttpClient ana)`.
- [WalkCategoriesAsync](../../tests/Finance.Api.Tests/Assistant/ApiContractTests.cs#L121): `Task WalkCategoriesAsync(HttpClient ana)`.
- [Statement](../../tests/Finance.Api.Tests/Assistant/ApiContractTests.cs#L132): `PluggyTransactionsResponse Statement(string accountId, string? cursor)`.
- [NewEnvelope](../../tests/Finance.Api.Tests/Assistant/ApiContractTests.cs#L143): `object NewEnvelope(Guid installation)`.
- [SendWithVersion](../../tests/Finance.Api.Tests/Assistant/ApiContractTests.cs#L150): `Task<HttpResponseMessage> SendWithVersion(HttpClient client, HttpMethod method, string route, EntityTagHeaderValue version, object body)`.
- [Record](../../tests/Finance.Api.Tests/Assistant/ApiContractTests.cs#L157): `Task<JsonElement> Record(string route, Task<HttpResponseMessage> call, HttpStatusCode expected = HttpStatusCode.OK)`.
- [CollectPaths](../../tests/Finance.Api.Tests/Assistant/ApiContractTests.cs#L172): `void CollectPaths(JsonElement element, string path, SortedSet<string> paths)`.
- [CompareWithSavedSnapshot](../../tests/Finance.Api.Tests/Assistant/ApiContractTests.cs#L189): `void CompareWithSavedSnapshot(string current, [CallerFilePath] string testFile = "")`.

## tests/Finance.Api.Tests/Assistant/ApplicationModeTests.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/Assistant/ApplicationModeTests.cs)

### ApplicationModeTests

- [Factory](../../tests/Finance.Api.Tests/Assistant/ApplicationModeTests.cs#L12): `WebApplicationFactory<Program> Factory(string? mode, string? personal = Personal)`.
- [AssistantDoesNotExposeTheLab](../../tests/Finance.Api.Tests/Assistant/ApplicationModeTests.cs#L21): `Task AssistantDoesNotExposeTheLab(string route)`.
- [MissingModeKeepsTheLabPage](../../tests/Finance.Api.Tests/Assistant/ApplicationModeTests.cs#L32): `Task MissingModeKeepsTheLabPage(string? mode)`.
- [RejectsInvalidOrSimultaneousMode](../../tests/Finance.Api.Tests/Assistant/ApplicationModeTests.cs#L42): `void RejectsInvalidOrSimultaneousMode(string mode)`.
- [AssistantRequiresItsOwnValidConnection](../../tests/Finance.Api.Tests/Assistant/ApplicationModeTests.cs#L51): `void AssistantRequiresItsOwnValidConnection(string? connection)`.
- [AssistantRejectsTheLabCatalog](../../tests/Finance.Api.Tests/Assistant/ApplicationModeTests.cs#L62): `void AssistantRejectsTheLabCatalog(string catalog)`.

## tests/Finance.Api.Tests/Assistant/AssistantApiScenario.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/Assistant/AssistantApiScenario.cs)

### AssistantApiScenario

- [AssistantApiScenario](../../tests/Finance.Api.Tests/Assistant/AssistantApiScenario.cs#L20): `construtor AssistantApiScenario(IAssistantFixture fixture, Action<IServiceCollection>? configure = null)`.
- [LogIn](../../tests/Finance.Api.Tests/Assistant/AssistantApiScenario.cs#L43): `Task<HttpClient> LogIn(TestPerson person)`.
- [SignUpAndConfirm](../../tests/Finance.Api.Tests/Assistant/AssistantApiScenario.cs#L57): `Task SignUpAndConfirm(TestPerson person, IAssistantFixture fixture)`.
- [PreparePerson](../../tests/Finance.Api.Tests/Assistant/AssistantApiScenario.cs#L65): `Task<HttpClient> PreparePerson(TestPerson person, IAssistantFixture fixture, string name)`.
- [Dispose](../../tests/Finance.Api.Tests/Assistant/AssistantApiScenario.cs#L74): `void Dispose()`.

## tests/Finance.Api.Tests/Assistant/AssistantFixture.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/Assistant/AssistantFixture.cs)

### IAssistantFixture

- Sem métodos próprios (dados/contrato).

### AssistantFixture

- [AssistantFixture](../../tests/Finance.Api.Tests/Assistant/AssistantFixture.cs#L28): `construtor AssistantFixture(bool migrate = true)`.
- [MigrationContext](../../tests/Finance.Api.Tests/Assistant/AssistantFixture.cs#L55): `AssistantDbContext MigrationContext()`.
- [Context](../../tests/Finance.Api.Tests/Assistant/AssistantFixture.cs#L57): `AssistantDbContext Context()`.
- [ValidateOwnership](../../tests/Finance.Api.Tests/Assistant/AssistantFixture.cs#L60): `void ValidateOwnership(string database)`.
- [Dispose](../../tests/Finance.Api.Tests/Assistant/AssistantFixture.cs#L69): `void Dispose()`.

### TestPerson

- [New](../../tests/Finance.Api.Tests/Assistant/AssistantFixture.cs#L83): `TestPerson New()`.

### TestClock

- [GetUtcNow](../../tests/Finance.Api.Tests/Assistant/AssistantFixture.cs#L89): `DateTimeOffset GetUtcNow()`.
- [Advance](../../tests/Finance.Api.Tests/Assistant/AssistantFixture.cs#L90): `void Advance(TimeSpan time)`.

### TestMailbox

- [Receive](../../tests/Finance.Api.Tests/Assistant/AssistantFixture.cs#L100): `void Receive(string email, string purpose, string content)`.
- [Read](../../tests/Finance.Api.Tests/Assistant/AssistantFixture.cs#L101): `string[] Read(string email, string purpose)`.

### TestEmailSender

- [SendConfirmationLinkAsync](../../tests/Finance.Api.Tests/Assistant/AssistantFixture.cs#L107): `Task SendConfirmationLinkAsync(TUser user, string email, string confirmationLink)`.
- [SendPasswordResetLinkAsync](../../tests/Finance.Api.Tests/Assistant/AssistantFixture.cs#L109): `Task SendPasswordResetLinkAsync(TUser user, string email, string resetLink)`.
- [SendPasswordResetCodeAsync](../../tests/Finance.Api.Tests/Assistant/AssistantFixture.cs#L111): `Task SendPasswordResetCodeAsync(TUser user, string email, string resetCode)`.

## tests/Finance.Api.Tests/Assistant/AssistantPersistenceTests.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/Assistant/AssistantPersistenceTests.cs)

### AssistantPersistenceTests

- [UsesPostgreSqlWithOrWithoutDeclaredProvider](../../tests/Finance.Api.Tests/Assistant/AssistantPersistenceTests.cs#L10): `void UsesPostgreSqlWithOrWithoutDeclaredProvider(string? provider)`.
- [OldSqlServerConfigurationFailsExplainingWhatChanged](../../tests/Finance.Api.Tests/Assistant/AssistantPersistenceTests.cs#L22): `void OldSqlServerConfigurationFailsExplainingWhatChanged()`.
- [RejectsUnknownProviderName](../../tests/Finance.Api.Tests/Assistant/AssistantPersistenceTests.cs#L31): `void RejectsUnknownProviderName()`.
- [RejectsReservedOrLabDatabase](../../tests/Finance.Api.Tests/Assistant/AssistantPersistenceTests.cs#L37): `void RejectsReservedOrLabDatabase(string fixture)`.
- [MigrationHistoryKeepsTheIdAlreadyAppliedToExistingDatabases](../../tests/Finance.Api.Tests/Assistant/AssistantPersistenceTests.cs#L48): `void MigrationHistoryKeepsTheIdAlreadyAppliedToExistingDatabases()`.

## tests/Finance.Api.Tests/Assistant/CategoryClassifierTests.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/Assistant/CategoryClassifierTests.cs)

### CategoryClassifierTests

- [RecognizesWordsAndStems](../../tests/Finance.Api.Tests/Assistant/CategoryClassifierTests.cs#L7): `void RecognizesWordsAndStems(string description, string expected)`.
- [DoesNotGuessCategoryFromTheIntermediary](../../tests/Finance.Api.Tests/Assistant/CategoryClassifierTests.cs#L34): `void DoesNotGuessCategoryFromTheIntermediary(string description)`.
- [DoesNotClassifyPartOfAWord](../../tests/Finance.Api.Tests/Assistant/CategoryClassifierTests.cs#L44): `void DoesNotClassifyPartOfAWord(string description)`.
- [TransferComesFromTheTypeEvenWithAnotherCategorysDescription](../../tests/Finance.Api.Tests/Assistant/CategoryClassifierTests.cs#L56): `void TransferComesFromTheTypeEvenWithAnotherCategorysDescription()`.
- [SalaryOnlyForIncoming](../../tests/Finance.Api.Tests/Assistant/CategoryClassifierTests.cs#L60): `void SalaryOnlyForIncoming(decimal amount, string? expected)`.
- [PaymentAloneDoesNotBecomeSalary](../../tests/Finance.Api.Tests/Assistant/CategoryClassifierTests.cs#L67): `void PaymentAloneDoesNotBecomeSalary(string description, string? expected)`.

## tests/Finance.Api.Tests/Assistant/EmailSenderTransportTests.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/Assistant/EmailSenderTransportTests.cs)

### EmailSenderTransportTests

- [PlainTextLinkKeepsAValidQuerySeparator](../../tests/Finance.Api.Tests/Assistant/EmailSenderTransportTests.cs#L9): `Task PlainTextLinkKeepsAValidQuerySeparator(bool recover)`.
- [Receive](../../tests/Finance.Api.Tests/Assistant/EmailSenderTransportTests.cs#L32): `Task<string> Receive(TcpListener listener,CancellationToken ct)`.

## tests/Finance.Api.Tests/Assistant/FoundationTests.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/Assistant/FoundationTests.cs)

### FoundationTests

- [Factory](../../tests/Finance.Api.Tests/Assistant/FoundationTests.cs#L15): `WebApplicationFactory<Program> Factory(string keyring, bool fail = false)`.
- [LinuxConfigurationWithoutCertificateFailsWithoutStartingTheApp](../../tests/Finance.Api.Tests/Assistant/FoundationTests.cs#L25): `void LinuxConfigurationWithoutCertificateFailsWithoutStartingTheApp()`.
- [HealthNeedsNoAuthenticationAndExposesNoPersonalData](../../tests/Finance.Api.Tests/Assistant/FoundationTests.cs#L34): `Task HealthNeedsNoAuthenticationAndExposesNoPersonalData()`.
- [FailureHidesInternalDetailsAndIncludesCorrelation](../../tests/Finance.Api.Tests/Assistant/FoundationTests.cs#L46): `Task FailureHidesInternalDetailsAndIncludesCorrelation()`.
- [PersistedKeysSurviveRestartAndAreIsolatedFromTheLab](../../tests/Finance.Api.Tests/Assistant/FoundationTests.cs#L63): `void PersistedKeysSurviveRestartAndAreIsolatedFromTheLab()`.

### FailingStartupFilter

- [Configure](../../tests/Finance.Api.Tests/Assistant/FoundationTests.cs#L86): `Action<IApplicationBuilder> Configure(Action<IApplicationBuilder> next)`.

### TemporaryKeys

- [TemporaryKeys](../../tests/Finance.Api.Tests/Assistant/FoundationTests.cs#L96): `construtor TemporaryKeys()`.
- [Dispose](../../tests/Finance.Api.Tests/Assistant/FoundationTests.cs#L97): `void Dispose()`.

## tests/Finance.Api.Tests/Assistant/IdentityTests.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/Assistant/IdentityTests.cs)

### IdentityTests

- [SignUpSendsConfirmationAndProfileRequiresLogin](../../tests/Finance.Api.Tests/Assistant/IdentityTests.cs#L13): `Task SignUpSendsConfirmationAndProfileRequiresLogin()`.
- [NormalizedEmailIsUniqueAndLoginRequiresConfirmation](../../tests/Finance.Api.Tests/Assistant/IdentityTests.cs#L25): `Task NormalizedEmailIsUniqueAndLoginRequiresConfirmation()`.
- [Tokens](../../tests/Finance.Api.Tests/Assistant/IdentityTests.cs#L36): `Task<JsonElement> Tokens(AssistantApiScenario api, TestPerson person)`.
- [LogoutRevokesAccessRefreshAndAllSessions](../../tests/Finance.Api.Tests/Assistant/IdentityTests.cs#L43): `Task LogoutRevokesAccessRefreshAndAllSessions()`.
- [AccessExpiresIn30MinutesAndRefreshIn7Days](../../tests/Finance.Api.Tests/Assistant/IdentityTests.cs#L61): `Task AccessExpiresIn30MinutesAndRefreshIn7Days()`.
- [RecoveryUsesEmailWithoutReturningTheCodeAndRevokesPreviousTokens](../../tests/Finance.Api.Tests/Assistant/IdentityTests.cs#L76): `Task RecoveryUsesEmailWithoutReturningTheCodeAndRevokesPreviousTokens()`.
- [FiveFailuresLockTheAccountAndTooManyAttemptsReturn429](../../tests/Finance.Api.Tests/Assistant/IdentityTests.cs#L94): `Task FiveFailuresLockTheAccountAndTooManyAttemptsReturn429()`.
- [InvalidNameExplainsTheLimitInReadableText](../../tests/Finance.Api.Tests/Assistant/IdentityTests.cs#L116): `Task InvalidNameExplainsTheLimitInReadableText()`.
- [InvalidProfileKeepsTheNameAndCookiesAreNotAccepted](../../tests/Finance.Api.Tests/Assistant/IdentityTests.cs#L128): `Task InvalidProfileKeepsTheNameAndCookiesAreNotAccepted()`.
- [VariantsOfTheSameRouteNeitherBypassTheLimitNorEnableCookies](../../tests/Finance.Api.Tests/Assistant/IdentityTests.cs#L141): `Task VariantsOfTheSameRouteNeitherBypassTheLimitNorEnableCookies()`.

## tests/Finance.Api.Tests/Assistant/ImportTests.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/Assistant/ImportTests.cs)

### ImportTests

- [NewEnvelope](../../tests/Finance.Api.Tests/Assistant/ImportTests.cs#L7): `object NewEnvelope(Guid installation, Guid notificationEvent, string text = "Compra sintetica")`.
- [RedeliveryKeepsThePendingReviewAndConflictDoesNotOverwrite](../../tests/Finance.Api.Tests/Assistant/ImportTests.cs#L13): `Task RedeliveryKeepsThePendingReviewAndConflictDoesNotOverwrite()`.
- [ImportResponseKeepsTheNamesTheAppReads](../../tests/Finance.Api.Tests/Assistant/ImportTests.cs#L35): `Task ImportResponseKeepsTheNamesTheAppReads()`.
- [InstallationIsNotTransferredBetweenPeopleAndDisabledCaptureIsIgnored](../../tests/Finance.Api.Tests/Assistant/ImportTests.cs#L51): `Task InstallationIsNotTransferredBetweenPeopleAndDisabledCaptureIsIgnored()`.
- [RacingResendsCreateOnlyOnePendingReview](../../tests/Finance.Api.Tests/Assistant/ImportTests.cs#L61): `Task RacingResendsCreateOnlyOnePendingReview()`.
- [InvalidEnvelopeCreatesNoPendingReview](../../tests/Finance.Api.Tests/Assistant/ImportTests.cs#L71): `Task InvalidEnvelopeCreatesNoPendingReview(string field, string amount, int expected)`.
- [EnvelopeWithOldNamesIsRejectedWithoutCreatingAPendingReview](../../tests/Finance.Api.Tests/Assistant/ImportTests.cs#L91): `Task EnvelopeWithOldNamesIsRejectedWithoutCreatingAPendingReview()`.

## tests/Finance.Api.Tests/Assistant/MigratedSchemaTests.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/Assistant/MigratedSchemaTests.cs)

### MigratedSchemaTests

- [MigratedDatabaseHasTheSameColumnsAsTheCurrentModel](../../tests/Finance.Api.Tests/Assistant/MigratedSchemaTests.cs#L30): `Task MigratedDatabaseHasTheSameColumnsAsTheCurrentModel()`.
- [MigratedDatabaseHasTheSameConstraintsAsTheCurrentModel](../../tests/Finance.Api.Tests/Assistant/MigratedSchemaTests.cs#L37): `Task MigratedDatabaseHasTheSameConstraintsAsTheCurrentModel()`.
- [MigratedDatabaseHasTheSameIndexesAsTheCurrentModel](../../tests/Finance.Api.Tests/Assistant/MigratedSchemaTests.cs#L44): `Task MigratedDatabaseHasTheSameIndexesAsTheCurrentModel()`.
- [AssertSameSchema](../../tests/Finance.Api.Tests/Assistant/MigratedSchemaTests.cs#L51): `void AssertSameSchema(List<string> created, List<string> migrated)`.
- [ReadFromBothDatabasesAsync](../../tests/Finance.Api.Tests/Assistant/MigratedSchemaTests.cs#L57): `Task<(List<string> Migrated, List<string> Created)> ReadFromBothDatabasesAsync(string query)`.
- [ReadAsync](../../tests/Finance.Api.Tests/Assistant/MigratedSchemaTests.cs#L69): `Task<List<string>> ReadAsync(string connectionString, string query)`.

## tests/Finance.Api.Tests/Assistant/PaymentIntermediaryTests.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/Assistant/PaymentIntermediaryTests.cs)

### PaymentIntermediaryTests

- [OnlyTheIntermediaryHidesTheSeller](../../tests/Finance.Api.Tests/Assistant/PaymentIntermediaryTests.cs#L7): `void OnlyTheIntermediaryHidesTheSeller(string description)`.
- [VisibleSellerHidesNothing](../../tests/Finance.Api.Tests/Assistant/PaymentIntermediaryTests.cs#L16): `void VisibleSellerHidesNothing(string description)`.
- [RuleKeyIsNullForIntermediaryAndDescriptionWithoutLetters](../../tests/Finance.Api.Tests/Assistant/PaymentIntermediaryTests.cs#L25): `void RuleKeyIsNullForIntermediaryAndDescriptionWithoutLetters()`.

## tests/Finance.Api.Tests/Assistant/PersonalFixtureTests.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/Assistant/PersonalFixtureTests.cs)

### PersonalFixtureTests

- [OwnDatabaseNeitherUsesOldSchemaNorCleansAnotherCatalog](../../tests/Finance.Api.Tests/Assistant/PersonalFixtureTests.cs#L8): `Task OwnDatabaseNeitherUsesOldSchemaNorCleansAnotherCatalog()`.
- [MailboxAndClockAreNotSharedBetweenScenarios](../../tests/Finance.Api.Tests/Assistant/PersonalFixtureTests.cs#L24): `Task MailboxAndClockAreNotSharedBetweenScenarios()`.

## tests/Finance.Api.Tests/Assistant/PersonalPersistenceTests.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/Assistant/PersonalPersistenceTests.cs)

### PersonalPersistenceTests

- [PersonalMigrationKeepsMaxAmountAndFkRejectsCrossLink](../../tests/Finance.Api.Tests/Assistant/PersonalPersistenceTests.cs#L10): `Task PersonalMigrationKeepsMaxAmountAndFkRejectsCrossLink(string text)`.

## tests/Finance.Api.Tests/Assistant/PostgreSqlIntegrationTests.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/Assistant/PostgreSqlIntegrationTests.cs)

### PostgreSqlFactAttribute

- [PostgreSqlFactAttribute](../../tests/Finance.Api.Tests/Assistant/PostgreSqlIntegrationTests.cs#L14): `construtor PostgreSqlFactAttribute()`.

### PostgreSqlIntegrationTests

- [PersonalMigrationStoresAmountAndVersionInATemporaryDatabase](../../tests/Finance.Api.Tests/Assistant/PostgreSqlIntegrationTests.cs#L23): `Task PersonalMigrationStoresAmountAndVersionInATemporaryDatabase()`.
- [ApiAuthenticatesIsolatesPeopleAndRejectsConcurrentConfirmations](../../tests/Finance.Api.Tests/Assistant/PostgreSqlIntegrationTests.cs#L70): `Task ApiAuthenticatesIsolatesPeopleAndRejectsConcurrentConfirmations()`.
- [InvalidConfirmationPointsToTheRequestField](../../tests/Finance.Api.Tests/Assistant/PostgreSqlIntegrationTests.cs#L101): `Task InvalidConfirmationPointsToTheRequestField()`.
- [SeedPendingReview](../../tests/Finance.Api.Tests/Assistant/PostgreSqlIntegrationTests.cs#L128): `Task<Guid> SeedPendingReview(AssistantApiScenario api, AssistantFixture fixture)`.
- [Confirm](../../tests/Finance.Api.Tests/Assistant/PostgreSqlIntegrationTests.cs#L145): `Task<HttpResponseMessage> Confirm(HttpClient client, Guid id, object input, string etag)`.

## tests/Finance.Api.Tests/Assistant/ReviewIsolationTests.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/Assistant/ReviewIsolationTests.cs)

### ReviewIsolationTests

- [ReviewRequiresAuthentication](../../tests/Finance.Api.Tests/Assistant/ReviewIsolationTests.cs#L12): `Task ReviewRequiresAuthentication(string route)`.
- [TransactionBody](../../tests/Finance.Api.Tests/Assistant/ReviewIsolationTests.cs#L23): `object TransactionBody(string amount = "12.34", string date = "2026-10-03")`.
- [Seed](../../tests/Finance.Api.Tests/Assistant/ReviewIsolationTests.cs#L25): `Task<Guid> Seed(AssistantApiScenario api, AssistantFixture fixture, TestPerson person)`.
- [Send](../../tests/Finance.Api.Tests/Assistant/ReviewIsolationTests.cs#L40): `Task<HttpResponseMessage> Send(HttpClient client, HttpMethod method, string url, object? body = null, string? etag = null)`.
- [TwoPeopleNeitherReadNorChangeEachOthersData](../../tests/Finance.Api.Tests/Assistant/ReviewIsolationTests.cs#L48): `Task TwoPeopleNeitherReadNorChangeEachOthersData()`.
- [ReviewRejectsInvalidAndConflictWithoutChangesAndClearsEvidence](../../tests/Finance.Api.Tests/Assistant/ReviewIsolationTests.cs#L76): `Task ReviewRejectsInvalidAndConflictWithoutChangesAndClearsEvidence()`.
- [ExpirationBlocksConfirmationAndErasesText](../../tests/Finance.Api.Tests/Assistant/ReviewIsolationTests.cs#L113): `Task ExpirationBlocksConfirmationAndErasesText()`.
- [TwoConcurrentConfirmationsDoNotCreateTwoTransactions](../../tests/Finance.Api.Tests/Assistant/ReviewIsolationTests.cs#L129): `Task TwoConcurrentConfirmationsDoNotCreateTwoTransactions()`.
- [DiscardRemovesTextAndCreatesNoRecord](../../tests/Finance.Api.Tests/Assistant/ReviewIsolationTests.cs#L146): `Task DiscardRemovesTextAndCreatesNoRecord()`.
- [MaintenanceExpiresTextWithoutWaitingForThePersonToRead](../../tests/Finance.Api.Tests/Assistant/ReviewIsolationTests.cs#L161): `Task MaintenanceExpiresTextWithoutWaitingForThePersonToRead()`.
- [KeyLossNeitherErasesNorReinterpretsEvidence](../../tests/Finance.Api.Tests/Assistant/ReviewIsolationTests.cs#L176): `Task KeyLossNeitherErasesNorReinterpretsEvidence()`.

## tests/Finance.Api.Tests/Assistant/StoredValuesMigrationTests.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/Assistant/StoredValuesMigrationTests.cs)

### StoredValuesMigrationTests

- [MigrationTranslatesStoredCodesAndRevertsWithoutLosingAnything](../../tests/Finance.Api.Tests/Assistant/StoredValuesMigrationTests.cs#L18): `Task MigrationTranslatesStoredCodesAndRevertsWithoutLosingAnything()`.
- [CategoryOutsideTheListIsNotChangedByTheMigration](../../tests/Finance.Api.Tests/Assistant/StoredValuesMigrationTests.cs#L39): `Task CategoryOutsideTheListIsNotChangedByTheMigration()`.
- [SeedWithNewCodesAsync](../../tests/Finance.Api.Tests/Assistant/StoredValuesMigrationTests.cs#L52): `Task SeedWithNewCodesAsync(AssistantFixture fixture)`.
- [MigrateAsync](../../tests/Finance.Api.Tests/Assistant/StoredValuesMigrationTests.cs#L82): `Task MigrateAsync(AssistantFixture fixture, string? target)`.
- [ReadValuesAsync](../../tests/Finance.Api.Tests/Assistant/StoredValuesMigrationTests.cs#L88): `Task<List<string>> ReadValuesAsync(AssistantFixture fixture)`.
- [ExecuteAsync](../../tests/Finance.Api.Tests/Assistant/StoredValuesMigrationTests.cs#L110): `Task ExecuteAsync(AssistantFixture fixture, string sql)`.

## tests/Finance.Api.Tests/Assistant/TransactionHistoryTests.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/Assistant/TransactionHistoryTests.cs)

### TransactionHistoryTests

- [HistoryPagesAndFiltersWithoutExposingAnotherPersonsData](../../tests/Finance.Api.Tests/Assistant/TransactionHistoryTests.cs#L12): `Task HistoryPagesAndFiltersWithoutExposingAnotherPersonsData()`.
- [HistoryRejectsInvalidRangeAndPage](../../tests/Finance.Api.Tests/Assistant/TransactionHistoryTests.cs#L47): `Task HistoryRejectsInvalidRangeAndPage()`.
- [CategorySummarySplitsSourceExcludesTransfersAndIsolatesPerson](../../tests/Finance.Api.Tests/Assistant/TransactionHistoryTests.cs#L57): `Task CategorySummarySplitsSourceExcludesTransfersAndIsolatesPerson()`.
- [NewOpenFinanceTransaction](../../tests/Finance.Api.Tests/Assistant/TransactionHistoryTests.cs#L92): `OpenFinanceTransaction NewOpenFinanceTransaction(Guid person, Guid account, string identifier, decimal amount, DateTimeOffset date, string category, string? type = "CARD")`.
- [AddAccount](../../tests/Finance.Api.Tests/Assistant/TransactionHistoryTests.cs#L101): `OpenFinanceAccount AddAccount(Finance.Infrastructure.Assistant.AssistantDbContext db, Guid person, string fixture, string name, string type = "BANK")`.

## tests/Finance.Api.Tests/Lab/AccountCreationHttpTests.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/Lab/AccountCreationHttpTests.cs)

### AccountCreationHttpTests

- [CreateTrimsTheHolderAndReturnsTheLocation](../../tests/Finance.Api.Tests/Lab/AccountCreationHttpTests.cs#L7): `Task CreateTrimsTheHolderAndReturnsTheLocation()`.
- [CreateRejectsAnInvalidHolder](../../tests/Finance.Api.Tests/Lab/AccountCreationHttpTests.cs#L16): `Task CreateRejectsAnInvalidHolder(string json)`.
- [CreatingNamesakesGivesDistinctIds](../../tests/Finance.Api.Tests/Lab/AccountCreationHttpTests.cs#L32): `Task CreatingNamesakesGivesDistinctIds()`.

## tests/Finance.Api.Tests/Lab/AccountCreationPersistenceTests.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/Lab/AccountCreationPersistenceTests.cs)

### AccountCreationPersistenceTests

- [NamesakesAndUnicodePersistWithoutTruncation](../../tests/Finance.Api.Tests/Lab/AccountCreationPersistenceTests.cs#L6): `Task NamesakesAndUnicodePersistWithoutTruncation()`.
- [RejectionAndNotFoundCreateNoRows](../../tests/Finance.Api.Tests/Lab/AccountCreationPersistenceTests.cs#L31): `Task RejectionAndNotFoundCreateNoRows()`.

## tests/Finance.Api.Tests/Lab/AccountListHttpTests.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/Lab/AccountListHttpTests.cs)

### AccountListHttpTests

- [EmptyCreationAndExactEnvelope](../../tests/Finance.Api.Tests/Lab/AccountListHttpTests.cs#L6): `Task EmptyCreationAndExactEnvelope()`.

## tests/Finance.Api.Tests/Lab/AccountListPagingTests.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/Lab/AccountListPagingTests.cs)

### AccountListPagingTests

- [PagesAreStablyOrderedLosslessAndWithAnEncodedFilter](../../tests/Finance.Api.Tests/Lab/AccountListPagingTests.cs#L8): `Task PagesAreStablyOrderedLosslessAndWithAnEncodedFilter()`.
- [QueryMaterializesOnly21RowsWithoutCount](../../tests/Finance.Api.Tests/Lab/AccountListPagingTests.cs#L39): `Task QueryMaterializesOnly21RowsWithoutCount()`.

### Tracker

- [InitializedInstance](../../tests/Finance.Api.Tests/Lab/AccountListPagingTests.cs#L55): `object InitializedInstance(MaterializationInterceptionData data,object entity)`.
- [ReaderExecutingAsync](../../tests/Finance.Api.Tests/Lab/AccountListPagingTests.cs#L57): `ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(DbCommand command, CommandEventData eventData,InterceptionResult<DbDataReader> result,CancellationToken ct=default)`.

## tests/Finance.Api.Tests/Lab/AccountListParameterHttpTests.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/Lab/AccountListParameterHttpTests.cs)

### AccountListParameterHttpTests

- [InvalidQueryReturns400BeforeConnecting](../../tests/Finance.Api.Tests/Lab/AccountListParameterHttpTests.cs#L5): `Task InvalidQueryReturns400BeforeConnecting(string query)`.

## tests/Finance.Api.Tests/Lab/AccountListQueryReaderTests.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/Lab/AccountListQueryReaderTests.cs)

### AccountListQueryReaderTests

- [Read](../../tests/Finance.Api.Tests/Lab/AccountListQueryReaderTests.cs#L10): `AccountQuery Read(params (string Key,string Value)[] pairs)`.
- [DefaultsLeadingZerosAndLimits](../../tests/Finance.Api.Tests/Lab/AccountListQueryReaderTests.cs#L12): `void DefaultsLeadingZerosAndLimits()`.
- [DoesNotProduceAContinuationOutOfRange](../../tests/Finance.Api.Tests/Lab/AccountListQueryReaderTests.cs#L26): `void DoesNotProduceAContinuationOutOfRange()`.

## tests/Finance.Api.Tests/Lab/AccountListSearchTests.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/Lab/AccountListSearchTests.cs)

### AccountListSearchTests

- [SearchIsLiteralAndIgnoresCaseAndAccents](../../tests/Finance.Api.Tests/Lab/AccountListSearchTests.cs#L5): `Task SearchIsLiteralAndIgnoresCaseAndAccents()`.
- [LongTermAndVerificationIndependentOfThePage](../../tests/Finance.Api.Tests/Lab/AccountListSearchTests.cs#L24): `Task LongTermAndVerificationIndependentOfThePage()`.

## tests/Finance.Api.Tests/Lab/AccountListStateTests.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/Lab/AccountListStateTests.cs)

### AccountListStateTests

- [ReadKeepsValuesAndStateAndALaterQueryUpdatesTheBalance](../../tests/Finance.Api.Tests/Lab/AccountListStateTests.cs#L6): `Task ReadKeepsValuesAndStateAndALaterQueryUpdatesTheBalance()`.
- [CorruptionInTheExtraRowDoesNotReturnAPartialPage](../../tests/Finance.Api.Tests/Lab/AccountListStateTests.cs#L31): `Task CorruptionInTheExtraRowDoesNotReturnAPartialPage()`.
- [UnavailabilityIsNotAnEmptyList](../../tests/Finance.Api.Tests/Lab/AccountListStateTests.cs#L40): `Task UnavailabilityIsNotAnEmptyList()`.

## tests/Finance.Api.Tests/Lab/AccountListTestSupport.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/Lab/AccountListTestSupport.cs)

### AccountListTestSupport

- [Read](../../tests/Finance.Api.Tests/Lab/AccountListTestSupport.cs#L8): `Task<JsonElement> Read(LabApiScenario api, string query = "")`.
- [Prepare](../../tests/Finance.Api.Tests/Lab/AccountListTestSupport.cs#L16): `Task Prepare(SqlServerFixture fixture, int count)`.
- [Snapshot](../../tests/Finance.Api.Tests/Lab/AccountListTestSupport.cs#L24): `Task<string> Snapshot(SqlServerFixture fixture)`.

## tests/Finance.Api.Tests/Lab/AccountMovementHttpTests.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/Lab/AccountMovementHttpTests.cs)

### AccountMovementHttpTests

- [DepositAccumulatesAndTheBalanceCanBeQueried](../../tests/Finance.Api.Tests/Lab/AccountMovementHttpTests.cs#L7): `Task DepositAccumulatesAndTheBalanceCanBeQueried()`.
- [InvalidDepositKeepsState](../../tests/Finance.Api.Tests/Lab/AccountMovementHttpTests.cs#L25): `Task InvalidDepositKeepsState(string balance, string amount)`.
- [DepositDecimalsAndTrailingZerosAreExact](../../tests/Finance.Api.Tests/Lab/AccountMovementHttpTests.cs#L39): `Task DepositDecimalsAndTrailingZerosAreExact()`.
- [DepositOnANamesakeDoesNotChangeTheOtherAccount](../../tests/Finance.Api.Tests/Lab/AccountMovementHttpTests.cs#L51): `Task DepositOnANamesakeDoesNotChangeTheOtherAccount()`.
- [DepositToAMissingAccountDoesNotCreateIt](../../tests/Finance.Api.Tests/Lab/AccountMovementHttpTests.cs#L62): `Task DepositToAMissingAccountDoesNotCreateIt()`.
- [TwoEqualDepositRequestsAreTwoOperations](../../tests/Finance.Api.Tests/Lab/AccountMovementHttpTests.cs#L72): `Task TwoEqualDepositRequestsAreTwoOperations()`.
- [PartialAndFullWithdrawalsUpdateTheBalance](../../tests/Finance.Api.Tests/Lab/AccountMovementHttpTests.cs#L83): `Task PartialAndFullWithdrawalsUpdateTheBalance()`.
- [WithdrawalWithInsufficientBalanceKeepsState](../../tests/Finance.Api.Tests/Lab/AccountMovementHttpTests.cs#L96): `Task WithdrawalWithInsufficientBalanceKeepsState(string balance, string amount)`.
- [InvalidWithdrawalTakesPrecedenceOverAvailability](../../tests/Finance.Api.Tests/Lab/AccountMovementHttpTests.cs#L110): `Task InvalidWithdrawalTakesPrecedenceOverAvailability(string balance, string amount)`.
- [WithdrawalAfterARejectionUsesTheKeptBalance](../../tests/Finance.Api.Tests/Lab/AccountMovementHttpTests.cs#L124): `Task WithdrawalAfterARejectionUsesTheKeptBalance()`.
- [WithdrawalCentsAndTrailingZerosAreExact](../../tests/Finance.Api.Tests/Lab/AccountMovementHttpTests.cs#L138): `Task WithdrawalCentsAndTrailingZerosAreExact(string balance, string amount, string expected)`.
- [WithdrawalFromAMissingAccountDoesNotAffectAnother](../../tests/Finance.Api.Tests/Lab/AccountMovementHttpTests.cs#L152): `Task WithdrawalFromAMissingAccountDoesNotAffectAnother()`.

## tests/Finance.Api.Tests/Lab/AccountMovementPersistenceTests.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/Lab/AccountMovementPersistenceTests.cs)

### AccountMovementPersistenceTests

- [ConfirmedMovementsSurviveARestart](../../tests/Finance.Api.Tests/Lab/AccountMovementPersistenceTests.cs#L5): `Task ConfirmedMovementsSurviveARestart()`.
- [RejectionKeepsThePersistedState](../../tests/Finance.Api.Tests/Lab/AccountMovementPersistenceTests.cs#L35): `Task RejectionKeepsThePersistedState(string balance, string operation, string amount)`.
- [FractionalZerosDoNotChangeTheAmount](../../tests/Finance.Api.Tests/Lab/AccountMovementPersistenceTests.cs#L52): `Task FractionalZerosDoNotChangeTheAmount()`.

## tests/Finance.Api.Tests/Lab/AccountQueryHttpTests.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/Lab/AccountQueryHttpTests.cs)

### AccountQueryHttpTests

- [AnotherClientOnTheSameHostFindsTheAccount](../../tests/Finance.Api.Tests/Lab/AccountQueryHttpTests.cs#L7): `Task AnotherClientOnTheSameHostFindsTheAccount()`.
- [FindingAMissingAccountDoesNotCreateIt](../../tests/Finance.Api.Tests/Lab/AccountQueryHttpTests.cs#L18): `Task FindingAMissingAccountDoesNotCreateIt()`.
- [FindRejectsAnInvalidId](../../tests/Finance.Api.Tests/Lab/AccountQueryHttpTests.cs#L28): `Task FindRejectsAnInvalidId(string id)`.

## tests/Finance.Api.Tests/Lab/DatabaseIsolationTests.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/Lab/DatabaseIsolationTests.cs)

### DatabaseIsolationTests

- [RejectsAManualDatabaseAndMissingConfiguration](../../tests/Finance.Api.Tests/Lab/DatabaseIsolationTests.cs#L4): `void RejectsAManualDatabaseAndMissingConfiguration()`.
- [CleanupKeepsAnotherFixturesDatabase](../../tests/Finance.Api.Tests/Lab/DatabaseIsolationTests.cs#L11): `void CleanupKeepsAnotherFixturesDatabase()`.

## tests/Finance.Api.Tests/Lab/HostIsolationTests.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/Lab/HostIsolationTests.cs)

### HostIsolationTests

- [RestartingTheHostKeepsAccounts](../../tests/Finance.Api.Tests/Lab/HostIsolationTests.cs#L5): `Task RestartingTheHostKeepsAccounts()`.
- [HostsShareOnlyTheSameDatabase](../../tests/Finance.Api.Tests/Lab/HostIsolationTests.cs#L16): `Task HostsShareOnlyTheSameDatabase()`.

## tests/Finance.Api.Tests/Lab/HttpConcurrencyTests.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/Lab/HttpConcurrencyTests.cs)

### HttpConcurrencyTests

- [ConcurrentHostsKeepTheBalance](../../tests/Finance.Api.Tests/Lab/HttpConcurrencyTests.cs#L22): `Task ConcurrentHostsKeepTheBalance(bool withdrawal)`.

### WriteBarrier

- [SavingChangesAsync](../../tests/Finance.Api.Tests/Lab/HttpConcurrencyTests.cs#L11): `ValueTask<InterceptionResult<int>> SavingChangesAsync( DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)`.

## tests/Finance.Api.Tests/Lab/InputContractTests.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/Lab/InputContractTests.cs)

### InputContractTests

- [UnexpectedFailureHidesInternalDetails](../../tests/Finance.Api.Tests/Lab/InputContractTests.cs#L12): `Task UnexpectedFailureHidesInternalDetails()`.
- [CreateRejectsAnInvalidStructure](../../tests/Finance.Api.Tests/Lab/InputContractTests.cs#L48): `Task CreateRejectsAnInvalidStructure(string body)`.
- [CreateRejectsAnIncompatibleMediaType](../../tests/Finance.Api.Tests/Lab/InputContractTests.cs#L67): `Task CreateRejectsAnIncompatibleMediaType(string mediaType)`.
- [DepositWithAnInvalidContractIsRejectedWithoutChanges](../../tests/Finance.Api.Tests/Lab/InputContractTests.cs#L96): `Task DepositWithAnInvalidContractIsRejectedWithoutChanges(string body, string code)`.
- [DepositWithCombinedErrorsRespectsPrecedence](../../tests/Finance.Api.Tests/Lab/InputContractTests.cs#L110): `Task DepositWithCombinedErrorsRespectsPrecedence(string body, int status, string code)`.
- [DepositWithoutContentTypeIsRejected](../../tests/Finance.Api.Tests/Lab/InputContractTests.cs#L122): `Task DepositWithoutContentTypeIsRejected()`.
- [WithdrawalWithAnInvalidContractIsRejectedWithoutChanges](../../tests/Finance.Api.Tests/Lab/InputContractTests.cs#L133): `Task WithdrawalWithAnInvalidContractIsRejectedWithoutChanges(string body, string code)`.
- [MovementWithAnInvalidIdReturns400](../../tests/Finance.Api.Tests/Lab/InputContractTests.cs#L147): `Task MovementWithAnInvalidIdReturns400(string operation)`.
- [WithdrawalRejectsAnIncompatibleMediaType](../../tests/Finance.Api.Tests/Lab/InputContractTests.cs#L157): `Task WithdrawalRejectsAnIncompatibleMediaType(string mediaType)`.

### TestFailure

- [Configure](../../tests/Finance.Api.Tests/Lab/InputContractTests.cs#L41): `Action<IApplicationBuilder> Configure(Action<IApplicationBuilder> next)`.

## tests/Finance.Api.Tests/Lab/InvalidPersistedStateTests.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/Lab/InvalidPersistedStateTests.cs)

### InvalidPersistedStateTests

- [NeitherFixesNorMovesAnInvalidState](../../tests/Finance.Api.Tests/Lab/InvalidPersistedStateTests.cs#L7): `Task NeitherFixesNorMovesAnInvalidState(bool holder)`.
- [ConstraintsRejectInvalidComponents](../../tests/Finance.Api.Tests/Lab/InvalidPersistedStateTests.cs#L30): `Task ConstraintsRejectInvalidComponents(string assignment)`.

## tests/Finance.Api.Tests/Lab/LabApiScenario.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/Lab/LabApiScenario.cs)

### LabApiScenario

- [LabApiScenario](../../tests/Finance.Api.Tests/Lab/LabApiScenario.cs#L21): `construtor LabApiScenario(SqlServerFixture? fixture = null, Action<IServiceCollection>? services = null, string? connection = null)`.
- [Intercept](../../tests/Finance.Api.Tests/Lab/LabApiScenario.cs#L34): `void Intercept(IServiceCollection services, SqlServerFixture fixture, params IInterceptor[] interceptors)`.
- [Post](../../tests/Finance.Api.Tests/Lab/LabApiScenario.cs#L43): `Task<HttpResponseMessage> Post(string path, string json, string mediaType = "application/json")`.
- [Create](../../tests/Finance.Api.Tests/Lab/LabApiScenario.cs#L46): `Task<string> Create(string holder = "Ana")`.
- [Move](../../tests/Finance.Api.Tests/Lab/LabApiScenario.cs#L55): `Task<HttpResponseMessage> Move(string id, string operation, string amount)`.
- [Find](../../tests/Finance.Api.Tests/Lab/LabApiScenario.cs#L58): `Task Find(string id, string balance, string holder = "Ana")`.
- [Account](../../tests/Finance.Api.Tests/Lab/LabApiScenario.cs#L65): `Task<JsonElement> Account(HttpResponseMessage response, HttpStatusCode status, string balance, string holder = "Ana")`.
- [Error](../../tests/Finance.Api.Tests/Lab/LabApiScenario.cs#L83): `Task Error(HttpResponseMessage response, HttpStatusCode status, string code)`.
- [Dispose](../../tests/Finance.Api.Tests/Lab/LabApiScenario.cs#L95): `void Dispose()`.

## tests/Finance.Api.Tests/Lab/MigrationsTests.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/Lab/MigrationsTests.cs)

### MigrationsTests

- [ReapplyingMigrationsKeepsEveryAccount](../../tests/Finance.Api.Tests/Lab/MigrationsTests.cs#L6): `Task ReapplyingMigrationsKeepsEveryAccount()`.

## tests/Finance.Api.Tests/Lab/PageTests.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/Lab/PageTests.cs)

### PageTests

- [PageFilesAreServed](../../tests/Finance.Api.Tests/Lab/PageTests.cs#L7): `Task PageFilesAreServed(string path, string mediaType)`.
- [PageOffersOperationsAndANotice](../../tests/Finance.Api.Tests/Lab/PageTests.cs#L20): `Task PageOffersOperationsAndANotice()`.
- [MissingRouteDoesNotReturnThePageHtml](../../tests/Finance.Api.Tests/Lab/PageTests.cs#L33): `Task MissingRouteDoesNotReturnThePageHtml()`.

## tests/Finance.Api.Tests/Lab/PersistenceConcurrencyTests.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/Lab/PersistenceConcurrencyTests.cs)

### PersistenceConcurrencyTests

- [IntentionalRepeatIsNeitherDeduplicatedNorAffectsANamesake](../../tests/Finance.Api.Tests/Lab/PersistenceConcurrencyTests.cs#L19): `Task IntentionalRepeatIsNeitherDeduplicatedNorAffectsANamesake()`.
- [FiveConfirmedConflictsCauseAnOperationalFailure](../../tests/Finance.Api.Tests/Lab/PersistenceConcurrencyTests.cs#L40): `Task FiveConfirmedConflictsCauseAnOperationalFailure()`.

### ContinuousConflict

- [SavingChangesAsync](../../tests/Finance.Api.Tests/Lab/PersistenceConcurrencyTests.cs#L10): `ValueTask<InterceptionResult<int>> SavingChangesAsync( DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)`.

## tests/Finance.Api.Tests/Lab/PersistenceConfigurationTests.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/Lab/PersistenceConfigurationTests.cs)

### PersistenceConfigurationTests

- [InvalidConfigurationBlocksStartupWithoutExposingSecrets](../../tests/Finance.Api.Tests/Lab/PersistenceConfigurationTests.cs#L12): `void InvalidConfigurationBlocksStartupWithoutExposingSecrets(string connection)`.
- [UnavailabilityIsNot404NorMemoryAndLogsHideTheConnection](../../tests/Finance.Api.Tests/Lab/PersistenceConfigurationTests.cs#L26): `Task UnavailabilityIsNot404NorMemoryAndLogsHideTheConnection()`.
- [MissingSchemaReturns500](../../tests/Finance.Api.Tests/Lab/PersistenceConfigurationTests.cs#L51): `Task MissingSchemaReturns500()`.

### LogCapture

- [CreateLogger](../../tests/Finance.Api.Tests/Lab/PersistenceConfigurationTests.cs#L64): `ILogger CreateLogger(string categoryName)`.
- [Dispose](../../tests/Finance.Api.Tests/Lab/PersistenceConfigurationTests.cs#L65): `void Dispose()`.

### Logger

- [BeginScope](../../tests/Finance.Api.Tests/Lab/PersistenceConfigurationTests.cs#L68): `IDisposable? BeginScope(TState state)`.
- [IsEnabled](../../tests/Finance.Api.Tests/Lab/PersistenceConfigurationTests.cs#L69): `bool IsEnabled(LogLevel logLevel)`.
- [Log](../../tests/Finance.Api.Tests/Lab/PersistenceConfigurationTests.cs#L70): `void Log(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)`.

## tests/Finance.Api.Tests/Lab/PersistenceFailureTests.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/Lab/PersistenceFailureTests.cs)

### PersistenceFailureTests

- [FailureDoesNotRepeatTheWrite](../../tests/Finance.Api.Tests/Lab/PersistenceFailureTests.cs#L28): `Task FailureDoesNotRepeatTheWrite(bool after, bool movement)`.

### CommitFailure

- [TransactionCommittingAsync](../../tests/Finance.Api.Tests/Lab/PersistenceFailureTests.cs#L14): `ValueTask<InterceptionResult> TransactionCommittingAsync(DbTransaction transaction, TransactionEventData eventData, InterceptionResult result, CancellationToken cancellationToken = default)`.
- [TransactionCommittedAsync](../../tests/Finance.Api.Tests/Lab/PersistenceFailureTests.cs#L20): `Task TransactionCommittedAsync(DbTransaction transaction, TransactionEndEventData eventData, CancellationToken cancellationToken = default)`.

## tests/Finance.Api.Tests/Lab/PrecisionHttpTests.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/Lab/PrecisionHttpTests.cs)

### PrecisionHttpTests

- [DepositAtExactBoundariesKeepsDigits](../../tests/Finance.Api.Tests/Lab/PrecisionHttpTests.cs#L15): `Task DepositAtExactBoundariesKeepsDigits(string balance, string amount, string expected)`.
- [DepositWithAnInvalidResultKeepsState](../../tests/Finance.Api.Tests/Lab/PrecisionHttpTests.cs#L35): `Task DepositWithAnInvalidResultKeepsState(string balance, string amount, string code)`.
- [WithdrawalAtExactBoundariesKeepsDigits](../../tests/Finance.Api.Tests/Lab/PrecisionHttpTests.cs#L55): `Task WithdrawalAtExactBoundariesKeepsDigits(string balance, string amount, string expected)`.
- [WithdrawalWithAnInexactResultKeepsState](../../tests/Finance.Api.Tests/Lab/PrecisionHttpTests.cs#L74): `Task WithdrawalWithAnInexactResultKeepsState()`.
- [HistoryKeepsBoundariesN01ToN13](../../tests/Finance.Api.Tests/Lab/PrecisionHttpTests.cs#L89): `Task HistoryKeepsBoundariesN01ToN13(string initial, string op, string amount, string expected, bool accepted)`.

## tests/Finance.Api.Tests/Lab/SchemaRenameMigrationTests.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/Lab/SchemaRenameMigrationTests.cs)

### SchemaRenameMigrationTests

- [RevertingAndReapplyingTheRenameKeepsAccountsMovementsAndConstraints](../../tests/Finance.Api.Tests/Lab/SchemaRenameMigrationTests.cs#L14): `Task RevertingAndReapplyingTheRenameKeepsAccountsMovementsAndConstraints()`.
- [CheckConstraintsStillRejectInvalidRowsAfterTheRename](../../tests/Finance.Api.Tests/Lab/SchemaRenameMigrationTests.cs#L37): `Task CheckConstraintsStillRejectInvalidRowsAfterTheRename()`.
- [SingleAccountId](../../tests/Finance.Api.Tests/Lab/SchemaRenameMigrationTests.cs#L53): `Task<string> SingleAccountId(SqlServerFixture fixture)`.
- [Scalar](../../tests/Finance.Api.Tests/Lab/SchemaRenameMigrationTests.cs#L61): `Task<int> Scalar(SqlServerFixture fixture, string sql)`.

## tests/Finance.Api.Tests/Lab/SqlServerFixture.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/Lab/SqlServerFixture.cs)

### SqlServerFixture

- [SqlServerFixture](../../tests/Finance.Api.Tests/Lab/SqlServerFixture.cs#L16): `construtor SqlServerFixture(string? migration = null)`.
- [ValidateAdminConnection](../../tests/Finance.Api.Tests/Lab/SqlServerFixture.cs#L31): `string ValidateAdminConnection(string? connection)`.
- [Context](../../tests/Finance.Api.Tests/Lab/SqlServerFixture.cs#L42): `FinanceDbContext Context()`.
- [ValidateOwnership](../../tests/Finance.Api.Tests/Lab/SqlServerFixture.cs#L45): `void ValidateOwnership(string database)`.
- [Dispose](../../tests/Finance.Api.Tests/Lab/SqlServerFixture.cs#L51): `void Dispose()`.

## tests/Finance.Api.Tests/Lab/StatementConcurrencyTests.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/Lab/StatementConcurrencyTests.cs)

### StatementConcurrencyTests

- [TwoHostsDoNotDuplicateARecord](../../tests/Finance.Api.Tests/Lab/StatementConcurrencyTests.cs#L6): `Task TwoHostsDoNotDuplicateARecord(bool withdrawal)`.

## tests/Finance.Api.Tests/Lab/StatementFailureTests.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/Lab/StatementFailureTests.cs)

### StatementFailureTests

- [BalanceAndRecordHaveTheSameDurableResult](../../tests/Finance.Api.Tests/Lab/StatementFailureTests.cs#L6): `Task BalanceAndRecordHaveTheSameDurableResult(string point)`.
- [ExhaustedSequenceIsNotAMonetaryOverflow](../../tests/Finance.Api.Tests/Lab/StatementFailureTests.cs#L33): `Task ExhaustedSequenceIsNotAMonetaryOverflow()`.

## tests/Finance.Api.Tests/Lab/StatementHttpTests.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/Lab/StatementHttpTests.cs)

### StatementHttpTests

- [Read](../../tests/Finance.Api.Tests/Lab/StatementHttpTests.cs#L6): `Task<JsonElement> Read(LabApiScenario api, string url)`.
- [EmptyNamesakesAndExactFormat](../../tests/Finance.Api.Tests/Lab/StatementHttpTests.cs#L13): `Task EmptyNamesakesAndExactFormat()`.
- [FormatTakesPrecedenceOverLookup](../../tests/Finance.Api.Tests/Lab/StatementHttpTests.cs#L39): `Task FormatTakesPrecedenceOverLookup(string query)`.

## tests/Finance.Api.Tests/Lab/StatementInvalidStateTests.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/Lab/StatementInvalidStateTests.cs)

### StatementInvalidStateTests

- [CorruptionDoesNotBecomeInvalidInput](../../tests/Finance.Api.Tests/Lab/StatementInvalidStateTests.cs#L6): `Task CorruptionDoesNotBecomeInvalidInput(string sql)`.

## tests/Finance.Api.Tests/Lab/StatementMigrationTests.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/Lab/StatementMigrationTests.cs)

### StatementMigrationTests

- [MigrateKeepsTheReferenceWithoutInventingMovements](../../tests/Finance.Api.Tests/Lab/StatementMigrationTests.cs#L8): `Task MigrateKeepsTheReferenceWithoutInventingMovements()`.

## tests/Finance.Api.Tests/Lab/StatementPagingTests.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/Lab/StatementPagingTests.cs)

### StatementPagingTests

- [PositionStaysStableEvenWithANewMovementAndAClockGoingBack](../../tests/Finance.Api.Tests/Lab/StatementPagingTests.cs#L6): `Task PositionStaysStableEvenWithANewMovementAndAClockGoingBack()`.

## tests/Finance.Api.Tests/Lab/StatementRecordTests.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/Lab/StatementRecordTests.cs)

### StatementRecordTests

- [RecordsOnlyConfirmedAndKeepsThemAfterRestart](../../tests/Finance.Api.Tests/Lab/StatementRecordTests.cs#L6): `Task RecordsOnlyConfirmedAndKeepsThemAfterRestart()`.

## tests/Finance.Api.Tests/Lab/StatementRollbackTests.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/Lab/StatementRollbackTests.cs)

### StatementRollbackTests

- [FailedRollbackDoesNotAllowRetry](../../tests/Finance.Api.Tests/Lab/StatementRollbackTests.cs#L19): `Task FailedRollbackDoesNotAllowRetry()`.

### Conflict

- [SavingChangesAsync](../../tests/Finance.Api.Tests/Lab/StatementRollbackTests.cs#L11): `ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData e, InterceptionResult<int> result, CancellationToken ct=default)`.

### RollbackFailure

- [TransactionRollingBackAsync](../../tests/Finance.Api.Tests/Lab/StatementRollbackTests.cs#L16): `ValueTask<InterceptionResult> TransactionRollingBackAsync(DbTransaction t, TransactionEventData e, InterceptionResult result, CancellationToken ct=default)`.

## tests/Finance.Api.Tests/Lab/StatementTestSupport.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/Lab/StatementTestSupport.cs)

### StatementClock

- [GetUtcNow](../../tests/Finance.Api.Tests/Lab/StatementTestSupport.cs#L9): `DateTimeOffset GetUtcNow()`.

### StatementBarrier

- [SavingChangesAsync](../../tests/Finance.Api.Tests/Lab/StatementTestSupport.cs#L15): `ValueTask<InterceptionResult<int>> SavingChangesAsync( DbContextEventData e, InterceptionResult<int> result, CancellationToken ct = default)`.

### StatementFailure

- [TransactionCommittingAsync](../../tests/Finance.Api.Tests/Lab/StatementTestSupport.cs#L28): `ValueTask<InterceptionResult> TransactionCommittingAsync(DbTransaction t, TransactionEventData e, InterceptionResult result, CancellationToken ct = default)`.
- [TransactionCommittedAsync](../../tests/Finance.Api.Tests/Lab/StatementTestSupport.cs#L34): `Task TransactionCommittedAsync(DbTransaction t, TransactionEndEventData e, CancellationToken ct = default)`.

### SecondSaveFailure

- [SavingChangesAsync](../../tests/Finance.Api.Tests/Lab/StatementTestSupport.cs#L43): `ValueTask<InterceptionResult<int>> SavingChangesAsync( DbContextEventData e, InterceptionResult<int> result, CancellationToken ct = default)`.

## tests/Finance.Api.Tests/Pluggy/AccountTransactionsTests.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/Pluggy/AccountTransactionsTests.cs)

### AccountTransactionsTests

- [PagesCoverAllTransactionsWithoutRepeatsEvenWithEqualDates](../../tests/Finance.Api.Tests/Pluggy/AccountTransactionsTests.cs#L15): `Task PagesCoverAllTransactionsWithoutRepeatsEvenWithEqualDates()`.
- [NoPageGivenReturnsTheFirst](../../tests/Finance.Api.Tests/Pluggy/AccountTransactionsTests.cs#L49): `Task NoPageGivenReturnsTheFirst()`.
- [PageOutOfRangeIsInvalidData](../../tests/Finance.Api.Tests/Pluggy/AccountTransactionsTests.cs#L64): `Task PageOutOfRangeIsInvalidData(int page)`.
- [PrepareAsync](../../tests/Finance.Api.Tests/Pluggy/AccountTransactionsTests.cs#L80): `Task<(AssistantApiScenario Api, HttpClient Ana, OpenFinanceAccount Account)> PrepareAsync(AssistantFixture fixture)`.
- [PageAsync](../../tests/Finance.Api.Tests/Pluggy/AccountTransactionsTests.cs#L93): `Task<JsonElement> PageAsync(HttpClient client, Guid accountId, int page)`.
- [ErrorCodeAsync](../../tests/Finance.Api.Tests/Pluggy/AccountTransactionsTests.cs#L100): `Task<string?> ErrorCodeAsync(HttpResponseMessage response)`.

## tests/Finance.Api.Tests/Pluggy/CategoryRuleTests.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/Pluggy/CategoryRuleTests.cs)

### CategoryRuleTests

- [CategoryChosenInReviewBecomesARuleOnlyForWhoTaughtIt](../../tests/Finance.Api.Tests/Pluggy/CategoryRuleTests.cs#L14): `Task CategoryChosenInReviewBecomesARuleOnlyForWhoTaughtIt()`.
- [LearnsARuleOnlyWhenTheDescriptionShowsTheSeller](../../tests/Finance.Api.Tests/Pluggy/CategoryRuleTests.cs#L61): `Task LearnsARuleOnlyWhenTheDescriptionShowsTheSeller(string merchant, bool learns)`.
- [DeletingAMissingRuleAnswersWithStandardProblemDetails](../../tests/Finance.Api.Tests/Pluggy/CategoryRuleTests.cs#L99): `Task DeletingAMissingRuleAnswersWithStandardProblemDetails()`.

## tests/Finance.Api.Tests/Pluggy/OpenFinanceIsolationTests.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/Pluggy/OpenFinanceIsolationTests.cs)

### OpenFinanceIsolationTests

- [BlocksSomeoneElsesLegacyRegistrationAndUnavailabilityWithoutSaving](../../tests/Finance.Api.Tests/Pluggy/OpenFinanceIsolationTests.cs#L15): `Task BlocksSomeoneElsesLegacyRegistrationAndUnavailabilityWithoutSaving()`.
- [ImportsPastThe20thPageAndRollsBackWhenTheProviderFails](../../tests/Finance.Api.Tests/Pluggy/OpenFinanceIsolationTests.cs#L52): `Task ImportsPastThe20thPageAndRollsBackWhenTheProviderFails()`.

## tests/Finance.Api.Tests/Pluggy/OpenFinanceOwnershipTests.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/Pluggy/OpenFinanceOwnershipTests.cs)

### OpenFinanceOwnershipTests

- [ListsOnlyTheUsersItemsWithoutExposingOthersTotals](../../tests/Finance.Api.Tests/Pluggy/OpenFinanceOwnershipTests.cs#L11): `Task ListsOnlyTheUsersItemsWithoutExposingOthersTotals()`.
- [LegacyRequiresAdminLinkAndNeverReplacesTheProviderOwner](../../tests/Finance.Api.Tests/Pluggy/OpenFinanceOwnershipTests.cs#L25): `void LegacyRequiresAdminLinkAndNeverReplacesTheProviderOwner()`.
- [ReadsMoreThan20PagesAndAcceptsAnEmptyPageWithContinuation](../../tests/Finance.Api.Tests/Pluggy/OpenFinanceOwnershipTests.cs#L39): `Task ReadsMoreThan20PagesAndAcceptsAnEmptyPageWithContinuation()`.
- [RepeatedCursorFailsWithoutInfiniteLoop](../../tests/Finance.Api.Tests/Pluggy/OpenFinanceOwnershipTests.cs#L53): `Task RepeatedCursorFailsWithoutInfiniteLoop()`.

### FakeCurrentPerson

- Sem métodos próprios (dados/contrato).

## tests/Finance.Api.Tests/Pluggy/PluggyClientTests.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/Pluggy/PluggyClientTests.cs)

### PluggyClientTests

- [ListItemsAuthenticatesOnceWhileTheKeyIsValid](../../tests/Finance.Api.Tests/Pluggy/PluggyClientTests.cs#L11): `Task ListItemsAuthenticatesOnceWhileTheKeyIsValid()`.
- [RenewsKeyWhenPluggyAnswers401](../../tests/Finance.Api.Tests/Pluggy/PluggyClientTests.cs#L34): `Task RenewsKeyWhenPluggyAnswers401()`.
- [CreatesConnectTokenWithClientUserIdAndApiKey](../../tests/Finance.Api.Tests/Pluggy/PluggyClientTests.cs#L52): `Task CreatesConnectTokenWithClientUserIdAndApiKey()`.

### PluggyResponsesHandler

- [SendAsync](../../tests/Finance.Api.Tests/Pluggy/PluggyClientTests.cs#L81): `Task<HttpResponseMessage> SendAsync( HttpRequestMessage request, CancellationToken cancellationToken)`.
- [Json](../../tests/Finance.Api.Tests/Pluggy/PluggyClientTests.cs#L107): `HttpResponseMessage Json(HttpStatusCode status, object value)`.

## tests/Finance.Api.Tests/Pluggy/PluggyFake.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/Pluggy/PluggyFake.cs)

### PluggyFake

- [GetItemAsync](../../tests/Finance.Api.Tests/Pluggy/PluggyFake.cs#L12): `Task<PluggyItem> GetItemAsync(string itemId, CancellationToken cancellationToken)`.
- [ListItemsAsync](../../tests/Finance.Api.Tests/Pluggy/PluggyFake.cs#L15): `Task<PluggyItemsResponse> ListItemsAsync(CancellationToken cancellationToken)`.
- [ListAccountsAsync](../../tests/Finance.Api.Tests/Pluggy/PluggyFake.cs#L17): `Task<PluggyAccountsResponse> ListAccountsAsync(string itemId, CancellationToken cancellationToken)`.
- [ListTransactionsAsync](../../tests/Finance.Api.Tests/Pluggy/PluggyFake.cs#L22): `Task<PluggyTransactionsResponse> ListTransactionsAsync(string accountId, string? cursor, CancellationToken cancellationToken)`.
- [CreateConnectTokenAsync](../../tests/Finance.Api.Tests/Pluggy/PluggyFake.cs#L24): `Task<PluggyConnectTokenResponse> CreateConnectTokenAsync(string? clientUserId, CancellationToken cancellationToken)`.

## tests/Finance.Api.Tests/Pluggy/ReconciliationTests.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/Pluggy/ReconciliationTests.cs)

### ReconciliationTests

- [SummariesCountCardPurchasesAsSpendingAndIgnoreInternalMovements](../../tests/Finance.Api.Tests/Pluggy/ReconciliationTests.cs#L57): `Task SummariesCountCardPurchasesAsSpendingAndIgnoreInternalMovements()`.
- [UnpairReturnsBothToTotalsAndDoesNotPairAgain](../../tests/Finance.Api.Tests/Pluggy/ReconciliationTests.cs#L94): `Task UnpairReturnsBothToTotalsAndDoesNotPairAgain()`.
- [InvestmentStaysOutOfTotalsUntilThePersonRejectsIt](../../tests/Finance.Api.Tests/Pluggy/ReconciliationTests.cs#L120): `Task InvestmentStaysOutOfTotalsUntilThePersonRejectsIt()`.
- [SyncOrderDoesNotChangeThePairs](../../tests/Finance.Api.Tests/Pluggy/ReconciliationTests.cs#L161): `Task SyncOrderDoesNotChangeThePairs(string first, string segunda, string third)`.
- [OldPairThatBecomesATieIsUnpairedOnTheNextSync](../../tests/Finance.Api.Tests/Pluggy/ReconciliationTests.cs#L192): `Task OldPairThatBecomesATieIsUnpairedOnTheNextSync()`.
- [AnotherPersonNeitherUnpairsNorPairsAnasTransactions](../../tests/Finance.Api.Tests/Pluggy/ReconciliationTests.cs#L212): `Task AnotherPersonNeitherUnpairsNorPairsAnasTransactions()`.
- [MigrationFillsSignedAmountOfAlreadyImportedTransactions](../../tests/Finance.Api.Tests/Pluggy/ReconciliationTests.cs#L233): `Task MigrationFillsSignedAmountOfAlreadyImportedTransactions()`.
- [PrepareAnaAsync](../../tests/Finance.Api.Tests/Pluggy/ReconciliationTests.cs#L256): `Task<(AssistantApiScenario Api, HttpClient Ana, Dictionary<string, OpenFinanceAccount> Accounts)> PrepareAnaAsync(AssistantFixture fixture)`.
- [Api](../../tests/Finance.Api.Tests/Pluggy/ReconciliationTests.cs#L270): `AssistantApiScenario Api(AssistantFixture fixture, PluggyFake fake)`.
- [Statement](../../tests/Finance.Api.Tests/Pluggy/ReconciliationTests.cs#L275): `PluggyTransactionsResponse Statement(string accountId, string? cursor)`.
- [CreateAccountAsync](../../tests/Finance.Api.Tests/Pluggy/ReconciliationTests.cs#L282): `Task<OpenFinanceAccount> CreateAccountAsync(AssistantFixture fixture, PluggyFake fake, string email, string accountId, string type)`.
- [SyncAsync](../../tests/Finance.Api.Tests/Pluggy/ReconciliationTests.cs#L296): `Task<int> SyncAsync(HttpClient client, OpenFinanceAccount account)`.
- [CategoryTotalAsync](../../tests/Finance.Api.Tests/Pluggy/ReconciliationTests.cs#L304): `Task<decimal> CategoryTotalAsync(HttpClient client, string source)`.

## tests/Finance.Api.Tests/Pluggy/TestOpenFinanceAccounts.cs

[Abrir arquivo](../../tests/Finance.Api.Tests/Pluggy/TestOpenFinanceAccounts.cs)

### TestOpenFinanceAccounts

- [CreateAsync](../../tests/Finance.Api.Tests/Pluggy/TestOpenFinanceAccounts.cs#L12): `Task<OpenFinanceAccount> CreateAsync( AssistantDbContext db, PluggyFake fake, string email, string itemId, string accountId)`.
- [SyncAsync](../../tests/Finance.Api.Tests/Pluggy/TestOpenFinanceAccounts.cs#L25): `Task SyncAsync(HttpClient client, OpenFinanceAccount account)`.

## tests/Finance.Domain.Tests/AccountRestoreTests.cs

[Abrir arquivo](../../tests/Finance.Domain.Tests/AccountRestoreTests.cs)

### AccountRestoreTests

- [RestoresAValidState](../../tests/Finance.Domain.Tests/AccountRestoreTests.cs#L6): `void RestoresAValidState(string balance)`.
- [RejectsNull](../../tests/Finance.Domain.Tests/AccountRestoreTests.cs#L19): `void RejectsNull()`.
- [RejectsANonTrimmedHolder](../../tests/Finance.Domain.Tests/AccountRestoreTests.cs#L20): `void RejectsANonTrimmedHolder(string holder)`.
- [RejectsAnInvalidBalance](../../tests/Finance.Domain.Tests/AccountRestoreTests.cs#L27): `void RejectsAnInvalidBalance(string balance)`.

## tests/Finance.Domain.Tests/Assistant/CapturedNotificationTests.cs

[Abrir arquivo](../../tests/Finance.Domain.Tests/Assistant/CapturedNotificationTests.cs)

### CapturedNotificationTests

- [InvalidConfirmationKeepsThePendingReview](../../tests/Finance.Domain.Tests/Assistant/CapturedNotificationTests.cs#L11): `void InvalidConfirmationKeepsThePendingReview()`.
- [KeepsTheLocalDateAndInstantOfTheFirstReceipt](../../tests/Finance.Domain.Tests/Assistant/CapturedNotificationTests.cs#L22): `void KeepsTheLocalDateAndInstantOfTheFirstReceipt()`.
- [ConfirmationCreatesATransactionDatedByThePerson](../../tests/Finance.Domain.Tests/Assistant/CapturedNotificationTests.cs#L31): `void ConfirmationCreatesATransactionDatedByThePerson()`.
- [ConfirmedNotificationCannotBeReviewedOrConfirmedAgain](../../tests/Finance.Domain.Tests/Assistant/CapturedNotificationTests.cs#L42): `void ConfirmedNotificationCannotBeReviewedOrConfirmedAgain()`.
- [DeletingTheTransactionMarksTheNotificationDeleted](../../tests/Finance.Domain.Tests/Assistant/CapturedNotificationTests.cs#L52): `void DeletingTheTransactionMarksTheNotificationDeleted()`.
- [ExpiresExactlyAtTheEndOfTheReviewWindow](../../tests/Finance.Domain.Tests/Assistant/CapturedNotificationTests.cs#L63): `void ExpiresExactlyAtTheEndOfTheReviewWindow()`.
- [ExpiredNotificationCannotBeConfirmed](../../tests/Finance.Domain.Tests/Assistant/CapturedNotificationTests.cs#L73): `void ExpiredNotificationCannotBeConfirmed()`.
- [DiscardedNotificationNeitherExpiresNorReopens](../../tests/Finance.Domain.Tests/Assistant/CapturedNotificationTests.cs#L83): `void DiscardedNotificationNeitherExpiresNorReopens()`.
- [IgnoredNotificationCannotBeReopenedOrConfirmed](../../tests/Finance.Domain.Tests/Assistant/CapturedNotificationTests.cs#L94): `void IgnoredNotificationCannotBeReopenedOrConfirmed()`.
- [PendingNotification](../../tests/Finance.Domain.Tests/Assistant/CapturedNotificationTests.cs#L105): `CapturedNotification PendingNotification()`.
- [NewNotification](../../tests/Finance.Domain.Tests/Assistant/CapturedNotificationTests.cs#L112): `CapturedNotification NewNotification()`.

## tests/Finance.Domain.Tests/Assistant/CnpjTests.cs

[Abrir arquivo](../../tests/Finance.Domain.Tests/Assistant/CnpjTests.cs)

### CnpjTests

- [ExtractsOnlyACnpjWithValidCheckDigits](../../tests/Finance.Domain.Tests/Assistant/CnpjTests.cs#L7): `void ExtractsOnlyACnpjWithValidCheckDigits(string text, string? expected)`.

## tests/Finance.Domain.Tests/Assistant/InstallationTests.cs

[Abrir arquivo](../../tests/Finance.Domain.Tests/Assistant/InstallationTests.cs)

### InstallationTests

- [StartsInactiveForItsPerson](../../tests/Finance.Domain.Tests/Assistant/InstallationTests.cs#L9): `void StartsInactiveForItsPerson()`.
- [RequiresAPerson](../../tests/Finance.Domain.Tests/Assistant/InstallationTests.cs#L20): `void RequiresAPerson()`.
- [AuthorizesOnlyTheConfiguredBanks](../../tests/Finance.Domain.Tests/Assistant/InstallationTests.cs#L24): `void AuthorizesOnlyTheConfiguredBanks()`.
- [UnsupportedBankKeepsThePreviousConsent](../../tests/Finance.Domain.Tests/Assistant/InstallationTests.cs#L35): `void UnsupportedBankKeepsThePreviousConsent()`.
- [CannotBeActivatedWithoutBanks](../../tests/Finance.Domain.Tests/Assistant/InstallationTests.cs#L47): `void CannotBeActivatedWithoutBanks()`.
- [PausedInstallationAuthorizesNothing](../../tests/Finance.Domain.Tests/Assistant/InstallationTests.cs#L51): `void PausedInstallationAuthorizesNothing()`.
- [NewInstallation](../../tests/Finance.Domain.Tests/Assistant/InstallationTests.cs#L62): `Installation NewInstallation()`.

## tests/Finance.Domain.Tests/Assistant/InternalTransferMatcherTests.cs

[Abrir arquivo](../../tests/Finance.Domain.Tests/Assistant/InternalTransferMatcherTests.cs)

### InternalTransferMatcherTests

- [TransferBetweenOwnAccountsBecomesAPair](../../tests/Finance.Domain.Tests/Assistant/InternalTransferMatcherTests.cs#L13): `void TransferBetweenOwnAccountsBecomesAPair()`.
- [CardBillPaymentBecomesAPair](../../tests/Finance.Domain.Tests/Assistant/InternalTransferMatcherTests.cs#L24): `void CardBillPaymentBecomesAPair()`.
- [DateGapIsLimitedToThreeDays](../../tests/Finance.Domain.Tests/Assistant/InternalTransferMatcherTests.cs#L33): `void DateGapIsLimitedToThreeDays(int hours, bool paired)`.
- [IncomingBeforeOutgoingAlsoPairs](../../tests/Finance.Domain.Tests/Assistant/InternalTransferMatcherTests.cs#L44): `void IncomingBeforeOutgoingAlsoPairs()`.
- [DoesNotPairWhenAnyRuleFails](../../tests/Finance.Domain.Tests/Assistant/InternalTransferMatcherTests.cs#L60): `void DoesNotPairWhenAnyRuleFails(string scenario, TransferCandidate outgoing, TransferCandidate incoming)`.
- [ClosestCandidateInTimeWins](../../tests/Finance.Domain.Tests/Assistant/InternalTransferMatcherTests.cs#L68): `void ClosestCandidateInTimeWins()`.
- [TieInDateGapLeavesBothUnpaired](../../tests/Finance.Domain.Tests/Assistant/InternalTransferMatcherTests.cs#L81): `void TieInDateGapLeavesBothUnpaired()`.
- [TieDoesNotFallBackToAMoreDistantCandidate](../../tests/Finance.Domain.Tests/Assistant/InternalTransferMatcherTests.cs#L92): `void TieDoesNotFallBackToAMoreDistantCandidate()`.
- [EachTransactionJoinsOnlyOnePair](../../tests/Finance.Domain.Tests/Assistant/InternalTransferMatcherTests.cs#L107): `void EachTransactionJoinsOnlyOnePair()`.
- [NoCandidatesMeansNoPairs](../../tests/Finance.Domain.Tests/Assistant/InternalTransferMatcherTests.cs#L121): `void NoCandidatesMeansNoPairs()`.
- [Candidate](../../tests/Finance.Domain.Tests/Assistant/InternalTransferMatcherTests.cs#L125): `TransferCandidate Candidate(Guid account, string? accountType, decimal signedAmount, int hours = 0, string currency = "BRL")`.

## tests/Finance.Domain.Tests/Assistant/InvestmentDescriptionTests.cs

[Abrir arquivo](../../tests/Finance.Domain.Tests/Assistant/InvestmentDescriptionTests.cs)

### InvestmentDescriptionTests

- [RecognizesMovingMoneyIntoOrOutOfInvestments](../../tests/Finance.Domain.Tests/Assistant/InvestmentDescriptionTests.cs#L7): `void RecognizesMovingMoneyIntoOrOutOfInvestments(string description)`.
- [IgnoresDescriptionsThatAreNotMoneyChangingPlaces](../../tests/Finance.Domain.Tests/Assistant/InvestmentDescriptionTests.cs#L17): `void IgnoresDescriptionsThatAreNotMoneyChangingPlaces(string? description)`.

## tests/Finance.Domain.Tests/Assistant/OpenFinanceTransactionTests.cs

[Abrir arquivo](../../tests/Finance.Domain.Tests/Assistant/OpenFinanceTransactionTests.cs)

### OpenFinanceTransactionTests

- [SignedAmountFollowsTheTypeNotTheSign](../../tests/Finance.Domain.Tests/Assistant/OpenFinanceTransactionTests.cs#L9): `void SignedAmountFollowsTheTypeNotTheSign(decimal amount, string? type, decimal expected)`.
- [UpdateRecalculatesTheSignedAmount](../../tests/Finance.Domain.Tests/Assistant/OpenFinanceTransactionTests.cs#L20): `void UpdateRecalculatesTheSignedAmount()`.
- [NewTransaction](../../tests/Finance.Domain.Tests/Assistant/OpenFinanceTransactionTests.cs#L30): `OpenFinanceTransaction NewTransaction(decimal amount, string? type)`.

## tests/Finance.Domain.Tests/Assistant/PersonalTransactionTests.cs

[Abrir arquivo](../../tests/Finance.Domain.Tests/Assistant/PersonalTransactionTests.cs)

### PersonalTransactionTests

- [ExpenseStartsWithUnidentifiedCategory](../../tests/Finance.Domain.Tests/Assistant/PersonalTransactionTests.cs#L11): `void ExpenseStartsWithUnidentifiedCategory()`.
- [KeepsTheExactAmountUpToDecimalCapacity](../../tests/Finance.Domain.Tests/Assistant/PersonalTransactionTests.cs#L23): `void KeepsTheExactAmountUpToDecimalCapacity(string text)`.
- [InvalidAmountLeavesTheTransactionUnchanged](../../tests/Finance.Domain.Tests/Assistant/PersonalTransactionTests.cs#L34): `void InvalidAmountLeavesTheTransactionUnchanged(string text)`.
- [InvalidFieldLeavesTheTransactionUnchanged](../../tests/Finance.Domain.Tests/Assistant/PersonalTransactionTests.cs#L48): `void InvalidFieldLeavesTheTransactionUnchanged(string field)`.
- [OldOrDifferentlyCasedCodesAreRejected](../../tests/Finance.Domain.Tests/Assistant/PersonalTransactionTests.cs#L73): `void OldOrDifferentlyCasedCodesAreRejected(string type, string category)`.
- [CorrectionKeepsIdentityAndOrigin](../../tests/Finance.Domain.Tests/Assistant/PersonalTransactionTests.cs#L86): `void CorrectionKeepsIdentityAndOrigin()`.
- [CorrectionTrimsTheSource](../../tests/Finance.Domain.Tests/Assistant/PersonalTransactionTests.cs#L98): `void CorrectionTrimsTheSource()`.
- [CorrectionCanMoveTheDate](../../tests/Finance.Domain.Tests/Assistant/PersonalTransactionTests.cs#L108): `void CorrectionCanMoveTheDate()`.
- [AnyCorrectionRecordsThePersonAsDateSource](../../tests/Finance.Domain.Tests/Assistant/PersonalTransactionTests.cs#L118): `void AnyCorrectionRecordsThePersonAsDateSource(string dateSource)`.
- [AssertUnchanged](../../tests/Finance.Domain.Tests/Assistant/PersonalTransactionTests.cs#L131): `void AssertUnchanged(PersonalTransaction transaction)`.
- [Parse](../../tests/Finance.Domain.Tests/Assistant/PersonalTransactionTests.cs#L137): `decimal Parse(string text)`.
- [Data](../../tests/Finance.Domain.Tests/Assistant/PersonalTransactionTests.cs#L139): `PersonalTransactionData Data(decimal amount = OriginalAmount)`.
- [NewTransaction](../../tests/Finance.Domain.Tests/Assistant/PersonalTransactionTests.cs#L142): `PersonalTransaction NewTransaction(PersonalTransactionData date, string confirmation = "automatic", string dateSource = EstimatedFromReceipt)`.

## tests/Finance.Domain.Tests/Assistant/PersonTests.cs

[Abrir arquivo](../../tests/Finance.Domain.Tests/Assistant/PersonTests.cs)

### PersonTests

- [DisplayNameIsTrimmed](../../tests/Finance.Domain.Tests/Assistant/PersonTests.cs#L7): `void DisplayNameIsTrimmed()`.
- [RequiresAnId](../../tests/Finance.Domain.Tests/Assistant/PersonTests.cs#L11): `void RequiresAnId()`.
- [AcceptsANameOf100Characters](../../tests/Finance.Domain.Tests/Assistant/PersonTests.cs#L15): `void AcceptsANameOf100Characters()`.
- [RejectsANameLongerThan100Characters](../../tests/Finance.Domain.Tests/Assistant/PersonTests.cs#L19): `void RejectsANameLongerThan100Characters()`.
- [BlankNameKeepsThePreviousOne](../../tests/Finance.Domain.Tests/Assistant/PersonTests.cs#L23): `void BlankNameKeepsThePreviousOne(string blank)`.

## tests/Finance.Domain.Tests/Assistant/TransactionReconciliationTests.cs

[Abrir arquivo](../../tests/Finance.Domain.Tests/Assistant/TransactionReconciliationTests.cs)

### TransactionReconciliationTests

- [PairLinksBothSides](../../tests/Finance.Domain.Tests/Assistant/TransactionReconciliationTests.cs#L9): `void PairLinksBothSides()`.
- [RejectedPairIsNeverPairedAgain](../../tests/Finance.Domain.Tests/Assistant/TransactionReconciliationTests.cs#L22): `void RejectedPairIsNeverPairedAgain()`.
- [UnpairedTransactionsCanBePairedAgain](../../tests/Finance.Domain.Tests/Assistant/TransactionReconciliationTests.cs#L37): `void UnpairedTransactionsCanBePairedAgain()`.
- [CannotPairWithItselfOrWithAnAlreadyPairedTransaction](../../tests/Finance.Domain.Tests/Assistant/TransactionReconciliationTests.cs#L53): `void CannotPairWithItselfOrWithAnAlreadyPairedTransaction()`.
- [UnpairAndRejectRequireTransactionsPairedWithEachOther](../../tests/Finance.Domain.Tests/Assistant/TransactionReconciliationTests.cs#L64): `void UnpairAndRejectRequireTransactionsPairedWithEachOther()`.
- [NeverPairsTransactionsOfDifferentPeople](../../tests/Finance.Domain.Tests/Assistant/TransactionReconciliationTests.cs#L75): `void NeverPairsTransactionsOfDifferentPeople()`.
- [RecognizedInvestmentIsAnInternalMovement](../../tests/Finance.Domain.Tests/Assistant/TransactionReconciliationTests.cs#L84): `void RecognizedInvestmentIsAnInternalMovement()`.
- [RejectedInvestmentIsNeverMarkedAgain](../../tests/Finance.Domain.Tests/Assistant/TransactionReconciliationTests.cs#L95): `void RejectedInvestmentIsNeverMarkedAgain()`.
- [NewTransaction](../../tests/Finance.Domain.Tests/Assistant/TransactionReconciliationTests.cs#L109): `OpenFinanceTransaction NewTransaction(decimal amount, string type, Guid? person = null)`.

## tests/Finance.Domain.Tests/Entities/AccountCreationTests.cs

[Abrir arquivo](../../tests/Finance.Domain.Tests/Entities/AccountCreationTests.cs)

### AccountCreationTests

- [ConstructorWithAValidNameStartsWithHolderAndZeroBalance](../../tests/Finance.Domain.Tests/Entities/AccountCreationTests.cs#L7): `void ConstructorWithAValidNameStartsWithHolderAndZeroBalance()`.
- [ConstructorRejectsANullHolder](../../tests/Finance.Domain.Tests/Entities/AccountCreationTests.cs#L17): `void ConstructorRejectsANullHolder()`.
- [ConstructorRejectsABlankHolder](../../tests/Finance.Domain.Tests/Entities/AccountCreationTests.cs#L26): `void ConstructorRejectsABlankHolder(string holder)`.
- [ConstructorTrimsOnlyTheEnds](../../tests/Finance.Domain.Tests/Entities/AccountCreationTests.cs#L40): `void ConstructorTrimsOnlyTheEnds(string given, string expected)`.
- [ConstructorWithTheSameNameCreatesIndependentAccounts](../../tests/Finance.Domain.Tests/Entities/AccountCreationTests.cs#L54): `void ConstructorWithTheSameNameCreatesIndependentAccounts()`.

## tests/Finance.Domain.Tests/Entities/AccountDepositTests.cs

[Abrir arquivo](../../tests/Finance.Domain.Tests/Entities/AccountDepositTests.cs)

### AccountDepositTests

- [DepositWithAValidAmountIncreasesTheBalance](../../tests/Finance.Domain.Tests/Entities/AccountDepositTests.cs#L12): `void DepositWithAValidAmountIncreasesTheBalance(decimal amount)`.
- [RepeatedDepositsAccumulateTheBalance](../../tests/Finance.Domain.Tests/Entities/AccountDepositTests.cs#L25): `void RepeatedDepositsAccumulateTheBalance()`.
- [DepositOfTenthsStaysExact](../../tests/Finance.Domain.Tests/Entities/AccountDepositTests.cs#L36): `void DepositOfTenthsStaysExact()`.
- [DepositOnANamesakeAccountDoesNotChangeTheOther](../../tests/Finance.Domain.Tests/Entities/AccountDepositTests.cs#L47): `void DepositOnANamesakeAccountDoesNotChangeTheOther()`.
- [DepositWithAnInvalidAmountIsRejectedWithoutChangingState](../../tests/Finance.Domain.Tests/Entities/AccountDepositTests.cs#L72): `void DepositWithAnInvalidAmountIsRejectedWithoutChangingState(decimal balance, decimal amount)`.

## tests/Finance.Domain.Tests/Entities/AccountPrecisionTests.cs

[Abrir arquivo](../../tests/Finance.Domain.Tests/Entities/AccountPrecisionTests.cs)

### AccountPrecisionTests

- [DepositAtRepresentableBoundariesKeepsTheExactResult](../../tests/Finance.Domain.Tests/Entities/AccountPrecisionTests.cs#L16): `void DepositAtRepresentableBoundariesKeepsTheExactResult( decimal balance, decimal amount, decimal expected)`.
- [DepositAboveCapacityIsRejectedWithoutChangingState](../../tests/Finance.Domain.Tests/Entities/AccountPrecisionTests.cs#L35): `void DepositAboveCapacityIsRejectedWithoutChangingState(decimal amount)`.
- [DepositWithAnInexactResultIsRejectedWithoutChangingState](../../tests/Finance.Domain.Tests/Entities/AccountPrecisionTests.cs#L49): `void DepositWithAnInexactResultIsRejectedWithoutChangingState()`.
- [WithdrawalAtRepresentableBoundariesKeepsTheExactResult](../../tests/Finance.Domain.Tests/Entities/AccountPrecisionTests.cs#L66): `void WithdrawalAtRepresentableBoundariesKeepsTheExactResult( decimal balance, decimal amount, decimal expected)`.
- [WithdrawalWithAnInexactResultIsRejectedWithoutChangingState](../../tests/Finance.Domain.Tests/Entities/AccountPrecisionTests.cs#L81): `void WithdrawalWithAnInexactResultIsRejectedWithoutChangingState()`.

## tests/Finance.Domain.Tests/Entities/AccountWithdrawalTests.cs

[Abrir arquivo](../../tests/Finance.Domain.Tests/Entities/AccountWithdrawalTests.cs)

### AccountWithdrawalTests

- [WithdrawalWithinTheBalanceSubtractsExactly](../../tests/Finance.Domain.Tests/Entities/AccountWithdrawalTests.cs#L17): `void WithdrawalWithinTheBalanceSubtractsExactly(decimal balance, decimal amount, decimal expected)`.
- [WithdrawalWithAnInvalidAmountIsRejectedBeforeCheckingTheBalance](../../tests/Finance.Domain.Tests/Entities/AccountWithdrawalTests.cs#L46): `void WithdrawalWithAnInvalidAmountIsRejectedBeforeCheckingTheBalance(decimal balance, decimal amount)`.
- [WithdrawalAboveTheBalanceIsRejectedWithoutChangingState](../../tests/Finance.Domain.Tests/Entities/AccountWithdrawalTests.cs#L67): `void WithdrawalAboveTheBalanceIsRejectedWithoutChangingState(decimal balance, decimal amount)`.
- [WithdrawalAfterARejectionUsesTheKeptBalance](../../tests/Finance.Domain.Tests/Entities/AccountWithdrawalTests.cs#L81): `void WithdrawalAfterARejectionUsesTheKeptBalance()`.

## tests/Finance.Domain.Tests/MovementTests.cs

[Abrir arquivo](../../tests/Finance.Domain.Tests/MovementTests.cs)

### MovementTests

- [KeepsValuesAndNormalizesTheInstant](../../tests/Finance.Domain.Tests/MovementTests.cs#L5): `void KeepsValuesAndNormalizesTheInstant(MovementType type)`.
- [RejectsAnInvalidState](../../tests/Finance.Domain.Tests/MovementTests.cs#L18): `void RejectsAnInvalidState(int type, decimal amount, decimal balance)`.
- [RejectsAMissingDate](../../tests/Finance.Domain.Tests/MovementTests.cs#L28): `void RejectsAMissingDate()`.

## tests/Finance.Mobile.Core.Tests/AssistantClientTests.cs

[Abrir arquivo](../../tests/Finance.Mobile.Core.Tests/AssistantClientTests.cs)

### AssistantClientTests

- [Ok](../../tests/Finance.Mobile.Core.Tests/AssistantClientTests.cs#L10): `HttpResponseMessage Ok(object value)`.
- [RenewsOnceAndRetriesWithTheNewBearer](../../tests/Finance.Mobile.Core.Tests/AssistantClientTests.cs#L11): `Task RenewsOnceAndRetriesWithTheNewBearer()`.
- [InFlightResponseExposesNoDataAfterLogout](../../tests/Finance.Mobile.Core.Tests/AssistantClientTests.cs#L22): `Task InFlightResponseExposesNoDataAfterLogout()`.
- [DeniedRefreshDoesNotRetryForever](../../tests/Finance.Mobile.Core.Tests/AssistantClientTests.cs#L32): `Task DeniedRefreshDoesNotRetryForever()`.

### Store

- [Read](../../tests/Finance.Mobile.Core.Tests/AssistantClientTests.cs#L7): `Tokens? Read()`.
- [Save](../../tests/Finance.Mobile.Core.Tests/AssistantClientTests.cs#L7): `void Save(Tokens value)`.
- [Clear](../../tests/Finance.Mobile.Core.Tests/AssistantClientTests.cs#L7): `void Clear()`.

### Handler

- [SendAsync](../../tests/Finance.Mobile.Core.Tests/AssistantClientTests.cs#L9): `Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,CancellationToken ct)`.

## tests/Finance.Mobile.Core.Tests/AssistantLabelsTests.cs

[Abrir arquivo](../../tests/Finance.Mobile.Core.Tests/AssistantLabelsTests.cs)

### AssistantLabelsTests

- [OpenFinanceCategoriesUseTheApiCodes](../../tests/Finance.Mobile.Core.Tests/AssistantLabelsTests.cs#L9): `void OpenFinanceCategoriesUseTheApiCodes()`.
- [PersonalCategoriesUseTheApiCodes](../../tests/Finance.Mobile.Core.Tests/AssistantLabelsTests.cs#L15): `void PersonalCategoriesUseTheApiCodes()`.
- [CategoryShowsThePortugueseLabel](../../tests/Finance.Mobile.Core.Tests/AssistantLabelsTests.cs#L21): `void CategoryShowsThePortugueseLabel(string? code, string expected)`.
- [LabelsInAListAreUnique](../../tests/Finance.Mobile.Core.Tests/AssistantLabelsTests.cs#L30): `void LabelsInAListAreUnique()`.
- [IndexPreselectsByCode](../../tests/Finance.Mobile.Core.Tests/AssistantLabelsTests.cs#L40): `void IndexPreselectsByCode(string? code, int expected)`.

## tests/Finance.Mobile.Core.Tests/DashboardModelsTests.cs

[Abrir arquivo](../../tests/Finance.Mobile.Core.Tests/DashboardModelsTests.cs)

### DashboardModelsTests

- [AggregatorSeparatesAccountsCardsAndCurrencies](../../tests/Finance.Mobile.Core.Tests/DashboardModelsTests.cs#L7): `void AggregatorSeparatesAccountsCardsAndCurrencies()`.
- [MaskKeepsOnlySafeSuffix](../../tests/Finance.Mobile.Core.Tests/DashboardModelsTests.cs#L25): `void MaskKeepsOnlySafeSuffix(string? value, string expected)`.

## tests/Finance.Mobile.Core.Tests/DashboardSyncTests.cs

[Abrir arquivo](../../tests/Finance.Mobile.Core.Tests/DashboardSyncTests.cs)

### DashboardSyncTests

- [ContinuesOtherAccountsKeepsCountsAndDoesNotReportPartialSuccess](../../tests/Finance.Mobile.Core.Tests/DashboardSyncTests.cs#L41): `Task ContinuesOtherAccountsKeepsCountsAndDoesNotReportPartialSuccess(bool incomplete)`.

### Store

- [Read](../../tests/Finance.Mobile.Core.Tests/DashboardSyncTests.cs#L12): `Tokens? Read()`.
- [Save](../../tests/Finance.Mobile.Core.Tests/DashboardSyncTests.cs#L13): `void Save(Tokens tokens)`.
- [Clear](../../tests/Finance.Mobile.Core.Tests/DashboardSyncTests.cs#L14): `void Clear()`.

### Handler

- [SendAsync](../../tests/Finance.Mobile.Core.Tests/DashboardSyncTests.cs#L19): `Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)`.

## tests/Finance.Mobile.Core.Tests/FailureMessageTests.cs

[Abrir arquivo](../../tests/Finance.Mobile.Core.Tests/FailureMessageTests.cs)

### FailureMessageTests

- [InvalidSessionHasItsOwnGuidance](../../tests/Finance.Mobile.Core.Tests/FailureMessageTests.cs#L9): `void InvalidSessionHasItsOwnGuidance()`.
- [NetworkFailureHasConnectionGuidance](../../tests/Finance.Mobile.Core.Tests/FailureMessageTests.cs#L13): `void NetworkFailureHasConnectionGuidance()`.
- [OtherHttpErrorKeepsTheApisSafeMessage](../../tests/Finance.Mobile.Core.Tests/FailureMessageTests.cs#L17): `void OtherHttpErrorKeepsTheApisSafeMessage()`.

## tests/Finance.Mobile.Core.Tests/NotificationEnvelopeTests.cs

[Abrir arquivo](../../tests/Finance.Mobile.Core.Tests/NotificationEnvelopeTests.cs)

### NotificationEnvelopeTests

- [OldQueuedEnvelopeGetsCurrentNamesWithoutChangingValues](../../tests/Finance.Mobile.Core.Tests/NotificationEnvelopeTests.cs#L8): `void OldQueuedEnvelopeGetsCurrentNamesWithoutChangingValues()`.
- [CurrentEnvelopeStaysTheSame](../../tests/Finance.Mobile.Core.Tests/NotificationEnvelopeTests.cs#L29): `void CurrentEnvelopeStaysTheSame()`.

## tests/Finance.Mobile.Core.Tests/NotificationIdentityTests.cs

[Abrir arquivo](../../tests/Finance.Mobile.Core.Tests/NotificationIdentityTests.cs)

### NotificationIdentityTests

- [UnchangedCallbackKeepsIdentityAndOriginalDay](../../tests/Finance.Mobile.Core.Tests/NotificationIdentityTests.cs#L5): `void UnchangedCallbackKeepsIdentityAndOriginalDay()`.
- [RemovalAndRepublishDoNotMergeEqualPurchases](../../tests/Finance.Mobile.Core.Tests/NotificationIdentityTests.cs#L11): `void RemovalAndRepublishDoNotMergeEqualPurchases()`.
- [UpdateCreatesRelatedIdentityWithoutChangingThePreviousOne](../../tests/Finance.Mobile.Core.Tests/NotificationIdentityTests.cs#L17): `void UpdateCreatesRelatedIdentityWithoutChangingThePreviousOne()`.

## tests/Finance.Mobile.Core.Tests/SessionTests.cs

[Abrir arquivo](../../tests/Finance.Mobile.Core.Tests/SessionTests.cs)

### SessionTests

- [LogoutClearsBeforeTheNetworkAndReportsOfflineFailure](../../tests/Finance.Mobile.Core.Tests/SessionTests.cs#L12): `Task LogoutClearsBeforeTheNetworkAndReportsOfflineFailure()`.
- [OnlineLogoutSendsThePreviousTokenAndClearsTheSession](../../tests/Finance.Mobile.Core.Tests/SessionTests.cs#L19): `Task OnlineLogoutSendsThePreviousTokenAndClearsTheSession()`.
- [NewPersonDoesNotReusePreviousCredentials](../../tests/Finance.Mobile.Core.Tests/SessionTests.cs#L25): `void NewPersonDoesNotReusePreviousCredentials()`.
- [EmptyTokenDoesNotChangeAValidSession](../../tests/Finance.Mobile.Core.Tests/SessionTests.cs#L30): `void EmptyTokenDoesNotChangeAValidSession()`.

### InMemoryStore

- [Read](../../tests/Finance.Mobile.Core.Tests/SessionTests.cs#L8): `Tokens? Read()`.
- [Save](../../tests/Finance.Mobile.Core.Tests/SessionTests.cs#L9): `void Save(Tokens tokens)`.
- [Clear](../../tests/Finance.Mobile.Core.Tests/SessionTests.cs#L10): `void Clear()`.

## tests/Finance.Mobile.Core.Tests/TypedAmountTests.cs

[Abrir arquivo](../../tests/Finance.Mobile.Core.Tests/TypedAmountTests.cs)

### TypedAmountTests

- [ConvertsWithoutLosingCents](../../tests/Finance.Mobile.Core.Tests/TypedAmountTests.cs#L7): `void ConvertsWithoutLosingCents(string text, string expected)`.
- [RejectsAmbiguousOrInexactInput](../../tests/Finance.Mobile.Core.Tests/TypedAmountTests.cs#L21): `void RejectsAmbiguousOrInexactInput(string? text)`.
