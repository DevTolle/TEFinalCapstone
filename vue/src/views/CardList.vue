<template>
  <div>
      <p>This is the card list page</p>
      <div v-for="card of listOfCards"
      v-bind:key="card.cardId">{{card.question}}</div>
  </div>
</template>

<script>
import cardService from '../services/cardService.js';

export default {
    data(){
        return {
            listOfCards: [],
        }
    },
    created() {
        cardService.getAllCardsByUserId(1)
            .then(response => {
                if(response.status == 200){
                    this.listOfCards = response.data;
                }
            })
    }
}
</script>

<style>

</style>