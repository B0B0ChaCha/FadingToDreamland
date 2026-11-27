
import {
    initializeApp,
    getApps,
    cert
} from "firebase-admin/app";

import {
    getFirestore
} from "firebase-admin/firestore";

export function getDatabase() {
    if (getApps().length === 0) {
        const projectId =
            process.env.FIREBASE_PROJECT_ID;

        const clientEmail =
            process.env.FIREBASE_CLIENT_EMAIL;

        const privateKey =
            process.env.FIREBASE_PRIVATE_KEY
                ?.replace(/\\n/g, "\n");

        if (!projectId || !clientEmail || !privateKey) {
            throw new Error(
                "Firebase credentials are missing."
            );
        }

        initializeApp({
            credential: cert({
                projectId,
                clientEmail,
                privateKey
            })
        });
    }

    return getFirestore();
}
