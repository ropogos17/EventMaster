type UserReducerType = {
    user: User | null
}

type User = {
    id: number
}

const initialState: UserReducerType = {
    user: null
}