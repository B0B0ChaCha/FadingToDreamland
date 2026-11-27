
import { getDatabase } from "./lib/firebase.js";

async function testConnection() {
    try {
        console.log("Connecting to Firebase...");

        const db = getDatabase();

        const snapshot = await db
            .collection("sessions")
            .limit(1)
            .get();

        console.log("Firebase connection successful!");

        console.log(
            "Documents retrieved:",
            snapshot.size
        );

        process.exit(0);

    } catch (error) {
        console.error("Firebase connection failed:");

        console.error(error);

        process.exit(1);
    }
}

testConnection();
