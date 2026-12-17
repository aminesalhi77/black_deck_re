namespace Helpshift;

[Nullable(0)]
[NullableContext(1)]
public class HelpshiftEvent
{
	public const string WIDGET_TOGGLE = "widgetToggle"; //Field offset: 0x0
	public const string LOGIN_IN_PROGRESS = "loginInProgress"; //Field offset: 0x0
	public const string REFRESH_USER_CREDENTIALS = "refreshUserCredentials"; //Field offset: 0x0
	public const string USER_IDENTITY_NOT_ENABLED = "userIdentityNotEnabled"; //Field offset: 0x0
	public const string USER_SESSION_EXPIRED = "userSessionExpired"; //Field offset: 0x0
	public const string IDENTITY_DATA_SYNC_FAILED = "identityDataSyncFailed"; //Field offset: 0x0
	public const string APP_ATTRIBUTES_LIMIT_EXCEEDED = "appAttributesLimitExceeded"; //Field offset: 0x0
	public const string LOGIN_CONFIG_INVALID = "loginConfigInvalid"; //Field offset: 0x0
	public const string APP_ATTRIBUTES_SYNC_FAILED = "appAttributesSyncFailed"; //Field offset: 0x0
	public const string MASTER_ATTRIBUTES_LIMIT_EXCEEDED = "masterAttributesLimitExceeded"; //Field offset: 0x0
	public const string MASTER_ATTRIBUTES_SYNC_FAILED = "masterAttributesSyncFailed"; //Field offset: 0x0
	public const string MASTER_ATTRIBUTES_VALIDATION_FAILED = "masterAttributesValidationFailed"; //Field offset: 0x0
	public const string ATTRIBUTES_DATA_INVALID = "attributesDataInvalid"; //Field offset: 0x0
	public const string DATA_MESSAGE_TYPE_SCREENSHOT_REQUEST = "screenshot_request"; //Field offset: 0x0
	public const string DATA_MESSAGE_TYPE_APP_REVIEW_REQUEST = "app_review_request"; //Field offset: 0x0
	public const string APP_ATTRIBUTES_VALIDATION_FAILED = "appAttributesValidationFailed"; //Field offset: 0x0
	public const string DATA_SIZE = "size"; //Field offset: 0x0
	public const string IDENTITY_TOKEN_INVALID = "identityTokenInvalid"; //Field offset: 0x0
	public const string LOGIN_CONFIG_SIZE_LIMIT_EXCEEDED = "loginConfigSizeLimitExceeded"; //Field offset: 0x0
	public const string METADATA_EMPTY_KEY_OR_VALUE = "metadataEmptyKeyOrValue"; //Field offset: 0x0
	public const string EMPTY_DATA = "emptyData"; //Field offset: 0x0
	public const string METADATA_EXCEEDED_VALUE_LENGTH_LIMIT = "metadataExceededValueLengthLimit"; //Field offset: 0x0
	public const string EXCEEDED_VALUE_LENGTH_LIMIT = "exceededValueLengthLimit"; //Field offset: 0x0
	public const string METADATA_EXCEEDED_KEY_LENGTH_LIMIT = "metadataExceededKeyLengthLimit"; //Field offset: 0x0
	public const string EXCEEDED_KEY_LENGTH_LIMIT = "exceededKeyLengthLimit"; //Field offset: 0x0
	public const string IDENTITY_DATA_INVALID = "identitiesDataInvalid"; //Field offset: 0x0
	public const string INVALID_DATA = "invalidData"; //Field offset: 0x0
	public const string UNKNOWN_ERROR = "unknownError"; //Field offset: 0x0
	public const string NETWORK_ERROR = "networkError"; //Field offset: 0x0
	public const string IAT_IS_MANDATORY = "iatIsMandatory"; //Field offset: 0x0
	public const string UID_OR_EMAIL_IS_MANDATORY = "uidOrEmailIsMandatory"; //Field offset: 0x0
	public const string IDENTITY_FEATURE_NOT_ENABLED = "identityFeatureNotEnabled"; //Field offset: 0x0
	public const string IDENTITIES_SIZE_LIMIT_EXCEEDED = "identitiesSizeLimitExceeded"; //Field offset: 0x0
	public const string INVALID_VALUE_TYPE = "invalidValueType"; //Field offset: 0x0
	public const string DATA_FILE_NAME = "fileName"; //Field offset: 0x0
	public const string DATA_CONTENT_TYPE = "contentType"; //Field offset: 0x0
	public const string DATA_URL = "url"; //Field offset: 0x0
	public const string DATA_LATEST_ISSUE_PUBLISH_ID = "latestIssuePublishId"; //Field offset: 0x0
	public const string DATA_LATEST_ISSUE_ID = "latestIssueId"; //Field offset: 0x0
	public const string CONVERSATION_STATUS = "conversationStatus"; //Field offset: 0x0
	public const string DATA_ADDITIONAL_FEEDBACK = "additionalFeedback"; //Field offset: 0x0
	public const string DATA_CSAT_RATING = "rating"; //Field offset: 0x0
	public const string CSAT_SUBMIT = "csatSubmit"; //Field offset: 0x0
	public const string DATA_IS_ISSUE_OPEN = "open"; //Field offset: 0x0
	public const string DATA_MESSAGE_TYPE_TEXT = "text"; //Field offset: 0x0
	public const string DATA_MESSAGE_BODY = "body"; //Field offset: 0x0
	public const string DATA_MESSAGE_TYPE = "type"; //Field offset: 0x0
	public const string MESSAGE_ADD = "messageAdd"; //Field offset: 0x0
	public const string DATA_MESSAGE = "message"; //Field offset: 0x0
	public const string CONVERSATION_START = "conversationStart"; //Field offset: 0x0
	public const string DATA_SDK_VISIBLE = "visible"; //Field offset: 0x0
	public const string DATA_MESSAGE_TYPE_ATTACHMENT = "attachment"; //Field offset: 0x0
	public const string CONVERSATION_END = "conversationEnd"; //Field offset: 0x0
	public const string CONVERSATION_REJECTED = "conversationRejected"; //Field offset: 0x0
	public const string CONVERSATION_RESOLVED = "conversationResolved"; //Field offset: 0x0
	public const string DATA_ATTACHMENTS = "attachments"; //Field offset: 0x0
	public const string DATA_CREATED_TIME = "createdTs"; //Field offset: 0x0
	public const string DATA_PUBLISH_ID = "publishId"; //Field offset: 0x0
	public const string AGENT_MESSAGE_RECEIVED = "agentMessageReceived"; //Field offset: 0x0
	public const string DATA_ACTION_TYPE_LINK = "link"; //Field offset: 0x0
	public const string DATA_ACTION_TYPE_CALL = "call"; //Field offset: 0x0
	public const string DATA_ACTION_TYPE = "actionData"; //Field offset: 0x0
	public const string DATA_ACTION = "actionType"; //Field offset: 0x0
	public const string ACTION_CLICKED = "userClickOnAction"; //Field offset: 0x0
	public const string DATA_MESSAGE_COUNT_FROM_CACHE = "fromCache"; //Field offset: 0x0
	public const string DATA_MESSAGE_COUNT = "count"; //Field offset: 0x0
	public const string RECEIVED_UNREAD_MESSAGE_COUNT = "receivedUnreadMessageCount"; //Field offset: 0x0
	public const string SDK_SESSION_ENDED = "helpshiftSessionEnded"; //Field offset: 0x0
	public const string SDK_SESSION_STARTED = "helpshiftSessionStarted"; //Field offset: 0x0
	public const string CONVERSATION_REOPENED = "conversationReopened"; //Field offset: 0x0
	public const string EXCEEDED_COUNT_LIMIT = "exceededCountLimit"; //Field offset: 0x0
	public const string METADATA_EXCEEDED_COUNT_LIMIT = "metadataExceededCountLimit"; //Field offset: 0x0

	public HelpshiftEvent() { }

}

