// JavaScript source code
function setRolesToUser(user, context, callback) {

    // Roles should only be set to verified users.

    //if (!user.email || !user.email_verified) {
    //  return callback(null, user, context);
    //}

    user.app_metadata = user.app_metadata || {};
    // You can add a Role based on what you want
    // In this case I check domain
    const addRolesToUser = function (user) {
        return ['user'];
    };

    const roles = addRolesToUser(user);

    user.app_metadata.roles = roles;
    auth0.users.updateAppMetadata(user.user_id, user.app_metadata)
        .then(function () {
            context.idToken['https://example.com/roles'] = user.app_metadata.roles;
            callback(null, user, context);
        })
        .catch(function (err) {
            callback(err);
        });


    var ManagementClient = require('auth0@2.23.0').ManagementClient;
    var management = new ManagementClient({
        token: auth0.accessToken,
        domain: auth0.domain
    });

    management.assignRolestoUser(
        { id: user.user_id },
        { "roles": ["rol_ZzzK2a8EiOL4f6j2"] },  // sample role ID of "Standard API Enduser"
        function (err) {
            if (err) {
                console.log('Error assigning role: ' + err);
            }
            callback(null, user, context);
        });

}