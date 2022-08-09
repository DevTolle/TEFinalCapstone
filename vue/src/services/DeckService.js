import axios from 'axios';

export default {

    getAllDecksByUserId() {
        return axios.get('deck');
    }
}