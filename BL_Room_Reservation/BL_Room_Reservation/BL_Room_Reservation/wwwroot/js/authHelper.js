window.authHelper = {
    login: async function (url, payload) {
        const response = await fetch(url, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            },
            credentials: 'same-origin',
            body: JSON.stringify(payload)
        });

        const contentType = response.headers.get("content-type");
        if (!contentType || !contentType.includes("application/json")) {
            return {
                isSuccess: false,
                errorMessage: "API endpoint did not return JSON."
            };
        }

        let data = null;
        try {
            data = await response.json();
        } catch {
            // Ignore if response body is empty
        }

        if (typeof data === 'object' && data !== null) {
            return {
                isSuccess: data?.isSuccess ?? response.ok,
                errorMessage: data?.errorMessage ?? data?.message ?? null,
                requiresEmailVerification: data?.requiresEmailVerification ?? false,
                isAccountDeleted: data?.isAccountDeleted ?? false
            };
        }

        return {
            isSuccess: data?.isSuccess ?? response.ok,
            errorMessage: data?.errorMessage ?? data?.message ?? null,
            requiresEmailVerification: data?.requiresEmailVerification ?? false,
            isAccountDeleted: data?.isAccountDeleted ?? false
        };
    },


    register: async function (url, payload) {
        const response = await fetch(url, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            },
            credentials: 'same-origin',
            body: JSON.stringify(payload)
        });

        const contentType = response.headers.get("content-type");
        if (!contentType || !contentType.includes("application/json")) {
            return {
                isSuccess: false,
                errorMessage: "API endpoint did not return JSON."
            };
        }

        let data = null;
        try {
            data = await response.json();
        } catch {
            // Ignore if response body is empty
        }

        if (typeof data === 'object' && data !== null) {
            return {
                isSuccess: data.isSuccess ?? data.success ?? response.ok,
                errorMessage: data.errorMessage ?? data.message ?? (response.ok ? null : 'Registration failed.')
            };
        }

        return {
            isSuccess: response.ok,
            errorMessage: response.ok ? null : 'Registration failed.'
        };
    },


    logout: async function (url) {
        const response = await fetch(url, {
            method: 'POST',
            credentials: 'same-origin'
        });

        return response.ok;
    },

    updateProfile: async function (url, payload) {
        const response = await fetch(url, {
            method: 'PUT',
            headers: {
                'Content-Type': 'application/json'
            },
            credentials: 'same-origin',
            body: JSON.stringify(payload)
        });

        return response.ok;
    },

    // deleteAccount: async function (url, payload) {
    //     const response = await fetch(url, {
    //         method: 'POST',
    //         headers: {
    //             'Content-Type': 'application/json'
    //         },
    //         credentials: 'same-origin',
    //         body: JSON.stringify(payload)
    //     });

    //     let data = null;
    //     try {
    //         data = await response.json();
    //     } catch {
    //         // Ignore if response body is empty
    //     }

    //     if (typeof data === 'object' && data !== null) {
    //         return {
    //             success: data.isSuccess ?? response.ok,
    //             message: data.errorMessage ?? (response.ok ? null : 'Failed to delete account.')
    //         };
    //     }

    //     return {
    //         success: response.ok,
    //         message: response.ok ? null : 'Failed to delete account.'
    //     };
    // }
    deleteAccount: async function (url, payload) {
        const response = await fetch(url, {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            credentials: 'same-origin',
            body: JSON.stringify(payload)
        });

        let data = null;
        try {
            data = await response.json();
        } catch { }

        // return {
        //     success: data?.success ?? response.ok,
        //     message: data?.message ?? data?.title ?? `HTTP ${response.status}: Failed to delete account.`
        // };
        return {
            success: data?.success ?? response.ok,
            message: data?.message ?? (data?.errors ? JSON.stringify(data.errors) : `HTTP ${response.status}: Failed to delete account.`)
        };

    }

};
