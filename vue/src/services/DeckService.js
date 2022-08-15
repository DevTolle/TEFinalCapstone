import axios from 'axios';

export default {

    getAllDecksByUserId() {
        return axios.get('deck');
    },

    createDeck(deck) {
        return axios.post('deck', deck)
    },
    modifyDeck(deck) {
        return axios.put(``, deck)
    }
}