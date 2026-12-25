import { MongoClient } from 'mongodb';
import { databaseName, mongoUrl } from './settings.ts';

const client: MongoClient = new MongoClient(mongoUrl);
await client.db(databaseName).dropDatabase();
await client.close();
