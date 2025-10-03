export interface UserDataResponse {
	users: Array<UserEntity>;
	ages: Array<AgePlusTwenty>;
	topColours: Array<TopColours>;
}

interface UserEntity {
	id: string;
	firstName: string;
	lastName: string;
	email: string;
	dob: string;
	favouriteColour: string;
}

interface AgePlusTwenty {
	userId: string;
	originalAge: number;
	agePlusTwenty: number;
}

interface TopColours {
	colour: string;
	count: number
}