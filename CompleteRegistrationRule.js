// this rule is being executed from Auth0 on signin/signup actions
function CompleteRegistrationRule(user, context, callback) {
    const request = require('request');

    user.app_metadata = user.app_metadata || {};
    if (user.app_metadata.id) {
        if (user.app_metadata.referenceId) {
            if (user.app_metadata.businessName && user.app_metadata.businessName.length > 0) {
                context.accessToken['https://mobilityintel.com/id'] = user.app_metadata.id;
                context.accessToken['https://mobilityintel.com/referenceId'] = user.app_metadata.referenceId;
                context.accessToken['https://mobilityintel.com/externalReferenceId'] = user.app_metadata.externalReferenceId;
                context.accessToken['https://mobilityintel.com/businessName'] = user.app_metadata.businessName;
                context.accessToken['https://mobilityintel.com/fullName'] = user.name;
                context.accessToken['https://mobilityintel.com/userName'] = user.nickname;
                context.accessToken['https://mobilityintel.com/email'] = user.email;
                return callback(null, user, context);
            }
        }
    }

    // You should make your requests over SSL to protect your app secrets.
    request.post({
        url: 'https://superapi.mobilityintel.com/api/Users',
        json: {
            code: 'nTSuKsKuj45n8jGHBeMUMn8v',
            fullName: user.name,
            userName: user.nickname,
            email: user.email,
            externalReferenceId: user.user_id,
            //phoneNumber: ''
        },
        timeout: 15000
    }, (err, response, body) => {
        if (err) return callback(new Error(err));

        user.app_metadata.id = user.app_metadata.id || body.id;
        user.app_metadata.referenceId = user.app_metadata.referenceId || body.referenceId;
        user.app_metadata.externalReferenceId = user.app_metadata.externalReferenceId || body.externalReferenceId;
        if (body.business !== null)
            user.app_metadata.businessName = user.app_metadata.businessName || body.business.name;

        context.accessToken['https://mobilityintel.com/id'] = user.app_metadata.id || body.id;
        context.accessToken['https://mobilityintel.com/referenceId'] = user.app_metadata.referenceId || body.referenceId;
        context.accessToken['https://mobilityintel.com/externalReferenceId'] = user.app_metadata.externalReferenceId || body.externalReferenceId;
        if (body.business !== null)
            context.accessToken['https://mobilityintel.com/businessName'] = user.app_metadata.businessName || body.business.name;
        context.accessToken['https://mobilityintel.com/fullName'] = user.name;
        context.accessToken['https://mobilityintel.com/userName'] = user.nickname;
        context.accessToken['https://mobilityintel.com/email'] = user.email;

        auth0.users.updateAppMetadata(user.user_id, user.app_metadata)
            .then(function () {
                callback(null, user, context);
            })
            .catch(function (err) {
                callback(err);
            });
    });
}