<template>
  <div>
    <h1>Deck List:</h1>
    <div v-for="deck of listOfDecks"
         v-bind:key="deck.deckId"> {{deck.deckName}}
    </div>
  </div>
</template>

<script>
import DeckService from '../services/DeckService.js';


export default {
    name: 'deckList',
    data(){
        return {
            listOfDecks: [],
        }
    },
    
    created() {
        DeckService.getAllDecksByUserId()
            .then(response => {
                if(response.status == 200){
                    this.listOfDecks = response.data;
                }
            })
    }

}

</script>

<style>

</style>