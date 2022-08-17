import axios from 'axios';

export default {

    getAllDecksByUserId() {
        return axios.get('deck');
    },

    createDeck(deck) {
        return axios.post('deck', deck)
    },
    modifyDeck(deck, id) {
        return axios.put(`/deck/${id}`, deck)
    },
    getDeck(id){
        return axios.get(`/deck/${id}`)
    }
}